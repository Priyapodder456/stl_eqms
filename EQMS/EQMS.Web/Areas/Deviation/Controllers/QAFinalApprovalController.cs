using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Hubs;
using EQMS.Service.Interface.Deviation;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EQMS.Web.Areas.Deviation.Controllers
{
    [Area("Deviation")]
    [Authorize]
    public class QAFinalApprovalController : Controller
    {
        private readonly IQaFinalApprovalService _service;
        private readonly ILogError _logger;
        private readonly IHubContext<NotificationHub> _notificationHub;

        public QAFinalApprovalController(IQaFinalApprovalService service,
            ILogError logger,
            IHubContext<NotificationHub> hub)
        {
            _service = service;
            _logger = logger;
            _notificationHub = hub;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<string> GetPendingDeviationList()
        {
            return await _service.GetPendingDeviationList(User.GetUserId());
        }

        public async Task<string> GetDetails(string deviationNo)
        {
            return await _service.GetDetails(deviationNo);
        }

        [HttpPost]
        public async Task<Result<DV_QA_FINAL_REVIEW>> AddOrUpdate([FromBody] DV_QA_FINAL_REVIEW model)
        {
            var result = new Result<DV_QA_FINAL_REVIEW>();
            try
            {
                var userId = Convert.ToInt32(User.GetUserId());
                var employeeName = User.GetEmployeeName();

                model.APPROVED_DATE = DateTime.Now;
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
                    if (model.IS_SUBMIT == "Y")
                    {
                        result.Message = ResponseMessage.SUCCESSFULLY_SUBMITTED;

                        if (model.NotificationUsers != null && model.NotificationUsers.Count > 0)
                        {
                            await _notificationHub.Clients.All.SendAsync("ReceiveMessageHandler", model.NotificationUsers, "New notification came");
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

        [HttpPost]
        public async Task<string> GetSearchData([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetSearchData(model);
        }
    }
}