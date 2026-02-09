using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Hubs;
using EQMS.Service.Interface.Deviation;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EQMS.Web.Areas.Deviation.Controllers
{
    [Area("Deviation")]
    public class InvestigationCapaController : Controller
    {
        private readonly IInvestigationCapaService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "dv_attachments";

        //private readonly string _folder = "attachments";
        private readonly IHubContext<NotificationHub> _notificationHub;

        public InvestigationCapaController(IInvestigationCapaService service, ILogError logger, IWebHostEnvironment env, IHubContext<NotificationHub> notificationHub)
        {
            _service = service;
            _logger = logger;
            _env = env;
            _notificationHub = notificationHub;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<string> GetDeviationList()
        {
            return await _service.GetDeviationList(User.GetUserId());
        }

        public async Task<string> GetReviewData(string deviationNo)
        {
            return await _service.GetReviewData(deviationNo, User.GetUserId());
        }


        public async Task<string> GetInvestigationDetails(string deviationNo)
        {
            return await _service.GetInvestigationDetails(deviationNo);
        }

        public async Task<string> GetPartialData(string deviationNo)
        {
            return await _service.GetPartialData(deviationNo);
        }

        public async Task<string> GetDeviationRaiser()
        {
            return await _service.GetDeviationRaiser();
        }

        public async Task<string> GetFunctionalApprover(string id)
        {
            return await _service.GetFunctionalApprover(id);
        }

        public async Task<string> GetCapa(string id)
        {
            return await _service.GetCapa(id);
        }

        public async Task<Result> DeleteAttachment([FromBody] DV_ATTACHMENT model)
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

        [HttpPost]
        public async Task<Result<DV_INVESTIGATION>> AddOrUpdate(DV_INVESTIGATION model, List<IFormFile> files)
        {
            var result = new Result<DV_INVESTIGATION>();
            try
            {
                model.INVESTIGATION_DATE = DateTime.Now;
                model.ENTRY_DATE = DateTime.Now;
                var userId = Convert.ToInt32(User.GetUserId());
                model.ATTACHMENTs = new List<DV_ATTACHMENT>();
                if (files != null)
                {
                    var attachmentId = _service.GetLastId("DV_ATTACHMENT", "ATTACHMENT_ID");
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
                            var attachment = new DV_ATTACHMENT
                            {
                                ATTACHMENT_ID = ++attachmentId,
                                ATTACHMENT_DATE = DateTime.Now,
                                ATTACHMENT_NAME = file.FileName,
                                ATTACHMENT_LINK = Path.Combine("\\", _folder, filename),
                                ATTACHMENT_FROM = "Dv_Investigation",
                                DEVIATION_NO = model.DEVIATION_NO,
                                USER_ID = userId,
                                ENTERED_BY = int.Parse(User.GetUserId()),
                                ENTERED_DATE = DateTime.Now,
                                ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString()
                            };
                            model.ATTACHMENTs.Add(attachment);
                        }
                    }
                }

                if (model == null)
                {
                    result.Success = false;
                    result.Message = "Model is null";
                    return result;
                }

                model.INVESTIGATE_BY = Convert.ToInt32(User.GetUserId());
                if (model.ID == 0)
                {
                    model.ENTRY_DATE = DateTime.Now;

                    await _service.Add(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    //model.INVESTIGATE_BY = Convert.ToInt32(User.GetUserId());
                    await _service.Update(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
                }
                result.Data = model;
                result.Success = true;
                if (model.IS_SUBMIT == "Y")
                {
                    result.Message = ResponseMessage.SUCCESSFULLY_SUBMITTED;
                    if (model.NotificationUsers != null)
                    {
                        if (model.NotificationUsers.Count > 0)
                        {
                            await _notificationHub.Clients.All.SendAsync("ReceiveMessageHandler", model.NotificationUsers, "New Notification came");
                        }
                    }
                }
                result.Data = model;
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                result.Success = false;
                result.Message = ex.Message;
            }
            return result;
        }

        //[HttpPost]
        //public async Task<string> GetFilteredReview([FromBody] ReportParams reportParams)
        //{
        //    //var userId = Convert.ToInt32(User.GetUserId());
        //    return await _service.GetFilteredReview(reportParams);
        //}
        [HttpPost]
        public async Task<string> GetFilteredReview([FromBody] ReportParams reportParams)
        {
            var userId = Convert.ToInt32(User.GetUserId());
            return await _service.GetFilteredReview(reportParams, userId);
        }
    }
}