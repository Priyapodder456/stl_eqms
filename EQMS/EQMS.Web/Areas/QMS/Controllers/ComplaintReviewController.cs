using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Service.Interface.QMS;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EQMS.Web.Areas.QMS.Controllers
{
    [Area("QMS")]
    [Authorize]
    public class ComplaintReviewController : Controller
    {
        public readonly IComplaintReviewService _service;
        public readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "attachments";

        public ComplaintReviewController(IComplaintReviewService service,
            ILogError logger,
            IWebHostEnvironment env)
        {
            _service = service;
            _logger = logger;
            _env = env;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<string> GetComplaintList()
        {
            return await _service.GetComplaintList(User.GetUserId());
        }

        public async Task<string> GetInvestigator(string complaintNo)
        {
            return await _service.GetInvestigator(complaintNo);
        }

        public async Task<string> Get(string complaintNo)
        {
            return await _service.GetReview(complaintNo);
        }

        [HttpPost]
        public async Task<string> ReviewList([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetReviewList(model);
        }

        [HttpPost]
        public async Task<Result<COMPLAINT_REVIEW>> AddOrUpdate(COMPLAINT_REVIEW model,
           List<IFormFile> files)
        {
            //if(!ModelState.IsValid)
            //{
            //     var err = ModelState.ErrorCount;
            //}
            var result = new Result<COMPLAINT_REVIEW>();
            try
            {
                var userId = Convert.ToInt32(User.GetUserId());
                var attachments = new List<CUSTOMER_COMPLAINT_ATTACHMENT>();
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
                                ATTACHMENT_FROM = "InitialReview",
                                COMPLAINT_NO = model.COMPLAINT_NO,
                                USER_ID = userId,
                                ENTERED_BY = User.GetUserId(),
                                ENTERED_DATE = DateTime.Now,
                                ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString()
                            };
                            attachments.Add(attachment);
                        }
                    }
                }
                model.ATTACHMENTs = attachments;

                if (model.IS_SUBMIT == "Y")
                    model.SUBMIT_DATE = DateTime.Now;

                if (model.ID == 0)
                {
                    model.REVIEWED_BY = userId;
                    model.ENTRY_DATE = DateTime.Now;
                    await _service.Add(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    model.REVIEWED_BY = userId;
                    await _service.Update(model);
                    result.Data = model;
                    result.Success = true;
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
    }
}