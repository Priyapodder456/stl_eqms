using EQMS.Domain.Common;
using EQMS.Domain.Entities;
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
    public class InitialAssessmentController : Controller
    {
        private readonly IInitialAssessmentService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "attachments";

        public InitialAssessmentController(IInitialAssessmentService service, ILogError logger, IWebHostEnvironment env)
        {
            _service = service;
            _logger = logger;
            _env = env;
        }

        public async Task<string> GetComplaintList()
        {
            return await _service.GetPendingComplaintList(User.GetUserId());
        }

        [AuthorizeCheck]
        public IActionResult ComplaintAssessment()
        {
            return View();
        }

        public async Task<string> GetInvestigators()
        {
            return await _service.GetInvestigators();
        }

        public async Task<string> GetAssessment(string complaintNo)
        {
            return await _service.GetAssessment(complaintNo);
        }

        [HttpPost]
        public async Task<Result<CUSTOMER_COMPLAINT>> AddOrUpdate(CUSTOMER_COMPLAINT model, List<IFormFile> files)
        {
            var result = new Result<CUSTOMER_COMPLAINT>();
            try
            {
                var userId = Convert.ToInt32(User.GetUserId());
                if (files != null)
                {
                    var attachmentId = _service.GetLastId("CUSTOMER_COMPLAINT_ATTACHMENT", "ATTACHMENT_ID");
                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            var filename = await FileManager.UploadFile(Path.Combine(_env.WebRootPath, _folder), file);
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
                                ATTACHMENT_NAME = file.FileName,
                                ATTACHMENT_LINK = Path.Combine("\\", _folder, filename),
                                ATTACHMENT_FROM = "InitialAssessment",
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
                model.RAISE_BY = int.Parse(User.GetUserId());

                if (model.COMPLAINT_REVIEW_ASSESMENTs.FirstOrDefault().ID == 0)
                {
                    await _service.Add(model);
                }
                else
                {
                    await _service.Update(model);
                }
                result.Data = model;
                result.Success = true;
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
        public async Task<string> GetCompliantReviews([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetReviewList(model);
        }

        public async Task<string> GetReviewData(string complaintNo)
        {
            return await _service.GetReviewData(complaintNo);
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
    }
}