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
    public class CapaStatusController : Controller
    {
        private readonly ICapaStatusService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "attachments";

        public CapaStatusController(ICapaStatusService _service, IWebHostEnvironment env, ILogError logger)
        {
            this._service = _service;
            _logger = logger;
            _env = env;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<string> GetComplaintList()
        {
            return await _service.GetComplaintList(User.GetUserId());
        }

        [HttpGet]
        public async Task<string> GetCapaStatusReview(string complaintNo)
        {
            return await _service.GetCapaStatusReview(complaintNo);
        }

        [HttpPost]
        public async Task<ListResult<CUSTOMER_COMPLAINT_ATTACHMENT>> AddOrUpdate([FromForm]CAPA_STATUS_REVIEW model, List<IFormFile> files)
        {
            if (!ModelState.IsValid)
            {
                var err = ModelState.ErrorCount;
            }
            var result = new ListResult<CUSTOMER_COMPLAINT_ATTACHMENT>();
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

                            var attachment = new CUSTOMER_COMPLAINT_ATTACHMENT
                            {
                                ATTACHMENT_ID = ++attachmentId,
                                ATTACHMENT_DATE = DateTime.Now,
                                //ATTACHMENT_FILE = fileBytes,
                                ATTACHMENT_NAME = file.FileName,
                                ATTACHMENT_LINK = Path.Combine("\\", _folder, filename),
                                ATTACHMENT_FROM = "CAPA",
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


                model.UPDATED_BY = userId;
                model.UPDATED_DATE = DateTime.Now;
                model.UPDATED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();

                foreach (var item in model.CapaList)
                {
                    item.UPDATED_BY = userId;
                    item.UPDATED_DATE = DateTime.Now;
                    item.UPDATED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();
                }

                await _service.UpdateCapa(model, attachments);
                result.Success = true;
                result.Data = attachments;
                result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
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
        public async Task<string> Search([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.Search(model);
        }
    }
}