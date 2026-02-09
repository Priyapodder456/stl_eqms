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
    public class CapaFunctionalApprovalController : Controller
    {
        private readonly ICapaFunctionalApprovalService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<NotificationHub> _notificationHub;

        public CapaFunctionalApprovalController(ICapaFunctionalApprovalService service, ILogError logger, IWebHostEnvironment env, IHubContext<NotificationHub> notificationHub)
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
            var userId = Convert.ToInt32(User.GetUserId());
            return await _service.GetReviewData(deviationNo, userId);
        }

        public async Task<string> GetFunctionalDetails(string deviationNo)
        {
            return await _service.GetFunctionalDetails(deviationNo);
        }

        public async Task<string> GetDeviationRaiser()
        {
            return await _service.GetDeviationRaiser();
        }

        [HttpPost]
        public async Task<Result<DV_FUNCTIONAL_APPROVAL>> AddOrUpdate(DV_FUNCTIONAL_APPROVAL model)
        {
            var result = new Result<DV_FUNCTIONAL_APPROVAL>();
            try
            {
                if (model == null)
                {
                    result.Success = false;
                    result.Message = "Model is null";
                    return result;
                }
                var userId = Convert.ToInt32(User.GetUserId());
                var employeeName = User.GetEmployeeName();
                model.APPROVED_BY = Convert.ToInt32(User.GetUserId());

                if (model.ID == 0)
                {
                    await _service.Add(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    await _service.Update(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
                }

                if (model.IS_SUBMIT == "Y")
                {
                    result.Message = ResponseMessage.SUCCESSFULLY_SUBMITTED;
                    if (model.NotificationUsers != null && model.NotificationUsers.Count > 0)
                    {
                        await _notificationHub.Clients.All.SendAsync("ReceiveMessageHandler", model.NotificationUsers, "New Notification came");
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

        [HttpPost]
        public async Task<string> GetFilteredReview([FromBody] ReportParams reportParams)
        {
            var userId = Convert.ToInt32(User.GetUserId());
            return await _service.GetFilteredReview(reportParams, userId);
        }
    }
}