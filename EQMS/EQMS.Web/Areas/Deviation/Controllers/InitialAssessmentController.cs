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
    public class InitialAssessmentController : Controller
    {
        private readonly IInitialAssessmentService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "attachments";
        private readonly IHubContext<NotificationHub> _notificationHub;

        public InitialAssessmentController(IInitialAssessmentService service, ILogError logger, IWebHostEnvironment env, IHubContext<NotificationHub> notificationHub)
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

        public async Task<string> GetDeviationRaiser()
        {
            return await _service.GetDeviationRaiser();
        }

        public async Task<string> GetAssessment(string deviationNo)
        {
            return await _service.GetAssessment(deviationNo);
        }

        public async Task<string> GetInvestigationTeam(string deviationNo)
        {
            return await _service.GetInvestigationTeam(deviationNo);
        }

        public async Task<string> GetPrveDeviationNo(string deviationNo)
        {
            return await _service.GetPrveDeviationNo(deviationNo);
        }

        [HttpPost]
        public async Task<Result<DV_INITIAL_ASSESSMENT>> AddOrUpdate(DV_INITIAL_ASSESSMENT model)
        {
            var error = ModelState.ErrorCount;
            var result = new Result<DV_INITIAL_ASSESSMENT>();
            try
            {
                model.ASSESS_BY = Convert.ToInt32(User.GetUserId());
                model.ASSESS_DATE = DateTime.Now;
                model.ENTRY_DATE = DateTime.Now;
                if (model == null)
                {
                    result.Success = false;
                    result.Message = "Model is null";
                    return result;
                }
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
                result.Data = model;
                result.Success = true;
                if (model.IS_SUBMIT == "Y")
                {
                    result.Message = ResponseMessage.SUCCESSFULLY_SUBMITTED;
                    if (model.NotificationUsers.Count > 0)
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