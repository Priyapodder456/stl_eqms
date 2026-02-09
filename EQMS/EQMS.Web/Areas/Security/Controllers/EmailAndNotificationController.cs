using EQMS.Domain.Entities;
using EQMS.Hubs;
using EQMS.Service.Interface.Deviation;
using EQMS.Utility.Static;
using EQMS.Utility;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using EQMS.Service.Interface.Security;
using EQMS.Domain.Common;

namespace EQMS.Web.Areas.Security.Controllers
{
    [Area("Security")]
    [Authorize]
    public class EmailAndNotificationController : Controller
    {
        private readonly IEmailAndNotificationService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "attachments";
        private readonly IHubContext<NotificationHub> _notificationHub;

        public EmailAndNotificationController(IEmailAndNotificationService service, ILogError logger, IWebHostEnvironment env, IHubContext<NotificationHub> notificationHub)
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
                                      
        public async Task<string> GetReviewData(string mstId)
        {
            return await _service.GetReviewData(mstId);
        }

        public async Task<string> GetAllUser()
        {
            return await _service.GetAllUser();
        }

        [HttpPost]
        public async Task<Result<EMAIL_GROUP_MST>> AddOrUpdate(EMAIL_GROUP_MST model)
        {
             var result = new Result<EMAIL_GROUP_MST>();
            try
            {
                if (model == null)
                {
                    result.Success = false;
                    result.Message = "Model is null";
                    return result;
                }

                if (model.MST_ID == 0)
                {
                    await _service.Add(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    await _service.Update(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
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

        [HttpPost]
        public async Task<string> GetFilteredReview([FromBody] ReportParams reportParams)
        {
            var userId = Convert.ToInt32(User.GetUserId());
            return await _service.GetFilteredReview(reportParams);
        }
    }
}
