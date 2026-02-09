using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Service.Interface;
using EQMS.Service.Interface.QMS;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Web.Areas.QMS.Controllers
{
    [Area("QMS")]
    [Authorize]
    public class ComplaintController : Controller
    {
        private readonly IComplaintService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "attachments";
        private readonly IBaseService<USER_INFO> _userService;
        private readonly IBaseService<EMAIL_GROUP_DTL> _emailGroupDtlService;
        private readonly IBaseService<EMAIL_GROUP_MST> _emailGroupMstService;

        public ComplaintController(IComplaintService service, ILogError logger,
            IWebHostEnvironment env, IBaseService<USER_INFO> userService, IBaseService<EMAIL_GROUP_DTL> emailGroupDtlService, IBaseService<EMAIL_GROUP_MST> emailGroupMstService)
        {
            _service = service;
            _logger = logger;
            _env = env;
            _userService = userService;
            _emailGroupDtlService = emailGroupDtlService;
            _emailGroupMstService = emailGroupMstService;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<string> GetComplaint(string complaintNo)
        {
            return await _service.Get(complaintNo);
        }

        [HttpGet]
        public async Task<IActionResult> GetCC(string complaintNo)
        {
            var data = await _service.Get()
                .Where(e => e.COMPLAINT_NO == complaintNo)
                .SelectMany(e => e.CC_GROUPs)
                .Join(
                    _emailGroupMstService.Get(),
                    cc => cc.GROUP_ID,
                    mst => mst.MST_ID,
                    (cc, mst) => new
                    {
                        cc.ID,
                        cc.COMPLAINT_NO,
                        Name = mst.NAME
                    }
                )
                .ToListAsync();

            return Ok(data);
        }


        [HttpPost]
        public async Task<string> GetComplaints([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetComplaints(model);
        }

        public async Task<ICollection<CUSTOMER_COMPLAINT_ATTACHMENT>> GetAttachment(string complaintNo)
        {
            return await _service.Get().Where(e => e.COMPLAINT_NO == complaintNo)
                .Include(e => e.CUSTOMER_COMPLAINT_ATTACHMENTs)
                .Select(e => e.CUSTOMER_COMPLAINT_ATTACHMENTs)
                .FirstOrDefaultAsync();
        }

        [HttpPost]
        public async Task<Result<CUSTOMER_COMPLAINT>> AddOrUpdate(CUSTOMER_COMPLAINT model, List<IFormFile> files)
        {

            if (!ModelState.IsValid)
            {
                var err = ModelState.ErrorCount;
            }
            var result = new Result<CUSTOMER_COMPLAINT>();
            try
            {
                var userId = Convert.ToInt32(User.GetUserId());

                // Handle email duplicate check
                if (!string.IsNullOrEmpty(model.SEND_CC) && model.SEND_TO.HasValue)
                {
                    // Get SEND_TO user's email
                    var sendToUser = await _userService.FindAsync(model.SEND_TO.Value);
                    if (sendToUser != null && !string.IsNullOrEmpty(sendToUser.EMAIL))
                    {
                        string sendToEmail = sendToUser.EMAIL.Trim().ToLower();

                        // Process CC list
                        var ccUserIds = model.SEND_CC.Split(',')
                            .Select(id => id.Trim())
                            .Where(id => !string.IsNullOrEmpty(id))
                            .ToList();

                        // Get and filter CC users based on email
                        var filteredCCIds = new List<string>();
                        foreach (var ccId in ccUserIds)
                        {
                            if (int.TryParse(ccId, out int id))
                            {
                                var emailDetails = await _emailGroupDtlService.GetAsync(e => e.USER_ID == id);
                                var emailDetail = emailDetails.FirstOrDefault();

                                if (emailDetail != null && !string.IsNullOrEmpty(emailDetail.EMAIL))
                                {
                                    if (emailDetail.EMAIL.Trim().ToLower() != sendToEmail)
                                    {
                                        filteredCCIds.Add(ccId);
                                    }
                                }
                            }
                        }

                        // Update the SEND_CC with filtered list
                        model.SEND_CC = string.Join(",", filteredCCIds);
                    }
                }

                if (files != null)
                {
                    var attachmentId = _service.GetLastId("CUSTOMER_COMPLAINT_ATTACHMENT", "ATTACHMENT_ID");
                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            var filename = await FileManager.UploadFile(
                                Path.Combine(_env.WebRootPath, _folder), file);
                            //string s = Convert.ToBase64String(fileBytes);

                            if (string.IsNullOrWhiteSpace(filename))
                            {
                                result.Success = false;
                                result.Message = "Invalid file type";
                                return result;
                            }

                            var attachment = new CUSTOMER_COMPLAINT_ATTACHMENT
                            {
                                ATTACHMENT_ID = ++attachmentId,
                                ATTACHMENT_DATE = DateTime.Now,
                                //ATTACHMENT_FILE = fileBytes,
                                ATTACHMENT_NAME = file.FileName,
                                ATTACHMENT_LINK = Path.Combine("\\", _folder, filename),
                                ATTACHMENT_FROM = "Raise",
                                COMPLAINT_NO = model.COMPLAINT_NO,
                                USER_ID = userId,
                                ENTERED_BY = User.GetUserId(),
                                ENTERED_DATE = DateTime.Now,
                                ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString()
                            };
                            model.CUSTOMER_COMPLAINT_ATTACHMENTs.Add(attachment);
                        }
                    }
                }

                if (string.IsNullOrEmpty(model.COMPLAINT_NO))
                {
                    model.RAISE_BY = userId;

                    //sevice.add
                    await _service.Add(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    await _service.Update(model);
                    result.Data = model;
                    result.Success = true;
                    if (model.IS_SUBMIT == "Y")
                    {
                        result.Message = "Complaint Submitted successfully!";
                    }
                    result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                result.Success = false;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        public async Task<Result> DeleteAttachment([FromBody] CUSTOMER_COMPLAINT_ATTACHMENT model)
        {
            var result = new Result();
            try
            {
                FileManager.DeleteFile(Path.Combine(_env.WebRootPath, model.ATTACHMENT_LINK[1..]));
                await _service.DeleteAttachment(model.ATTACHMENT_ID);
                result.Success = true;
                result.Message = ResponseMessage.SUCCESSFULLY_DELETED;
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                result.Success = false;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpGet]
        public async Task<string> GetGroupMail()
        {
            return await _service.GetGroupMail();
        }
    }
}