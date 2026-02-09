using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Hubs;
using EQMS.Service.Interface.Deviation;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace EQMS.Web.Areas.Deviation.Controllers
{
    [Area("Deviation")]
    public class CapaExecutionController : Controller
    {
        private readonly ICapaExecutionService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "dv_attachments";

        //private readonly string _folder = "attachments";
        private readonly IHubContext<NotificationHub> _notificationHub;

        public CapaExecutionController(ICapaExecutionService service, ILogError logger, IWebHostEnvironment env, IHubContext<NotificationHub> notificationHub)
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
            var userId = Convert.ToInt32(User.GetUserId());
            return await _service.GetDeviationList(userId);
        }

        public async Task<string> GetReviewData(string deviationNo)
        {
            return await _service.GetReviewData(deviationNo);
        }

        public async Task<string> GetCapa(string DEVIATION_NO)
        {
            return await _service.GetCapa(DEVIATION_NO);
        }

        public async Task<string> GetDeviationRaiser()
        {
            return await _service.GetDeviationRaiser();
        }

        [HttpPost]
        public async Task<Result<DV_CAPA_EXECUTION>> AddOrUpdate(DV_CAPA_EXECUTION model, List<IFormFile> files, [FromForm] string gridData)
        {
            var v = ModelState.IsValid;
            var result = new Result<DV_CAPA_EXECUTION>();
            try
            {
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
                                ATTACHMENT_FROM = "Dv_Capa_Execution",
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

                // Configure JSON serializer settings for dd/MM/yyyy format
                var settings = new JsonSerializerSettings
                {
                    DateFormatString = "dd/MM/yyyy",  // Changed to match your ConvertDate format
                    DateTimeZoneHandling = DateTimeZoneHandling.Local
                };

                // Parse the combined grid data with custom settings
                var capaPlans = JsonConvert.DeserializeObject<List<DV_CAPA_PLAN>>(gridData, settings);

                // Handle the Add or Update logic
                if (model.ID == 0)
                {
                    await _service.Add(model, capaPlans);
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    model.UPDATED_BY = Convert.ToInt32(User.GetUserId());
                    model.UPDATED_DATE = DateTime.Now;
                    await _service.Update(model, capaPlans);
                    result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
                }

                result.Data = model;
                result.Success = true;

                if (model.IS_SUBMIT == "Y")
                {
                    result.Message = ResponseMessage.SUCCESSFULLY_SUBMITTED;
                    if (model.NotificationUsers != null && model.NotificationUsers.Count > 0)
                    {
                        await _notificationHub.Clients.All.SendAsync("ReceiveMessageHandler", model.NotificationUsers, "New Notification came");
                    }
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
        public async Task<string> GetFilteredReview([FromBody] ReportParams reportParams)
        {
            reportParams.USER_ID = User.GetUserId();
            return await _service.GetFilteredReview(reportParams);
        }
    }
}