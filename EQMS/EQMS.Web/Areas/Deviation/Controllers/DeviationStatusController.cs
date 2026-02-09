using EQMS.Domain.Common;
using EQMS.Service.Interface.Deviation;
using EQMS.Utility;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Mvc;

namespace EQMS.Web.Areas.Deviation.Controllers
{
    [Area("Deviation")]
    public class DeviationStatusController : Controller
    {
        private readonly IDeviationStatusService _service;
        private readonly ILogError _logger;

        public DeviationStatusController(IDeviationStatusService service, ILogError logger)
        {
            _service = service;
            _logger = logger;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<string> GetDeviationNumbers()
        {
            return await _service.DeviationNumbers();
        }

        public async Task<string> GetLocations()
        {
            return await _service.GetLocations();
        }

        public async Task<string> GetMarkets()
        {
            return await _service.GetMarket();
        }

        public async Task<string> GetDeviationAreas()
        {
            return await _service.GetDeviationAreas();
        }

        [HttpPost]
        public async Task<string> GetDeviations([FromBody] ReportParams model)
        {
            return await _service.GetDeviations(model);
        }

        [HttpPost]
        public async Task<string> GetCAPADeviationList([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetCAPADeviationList(model);
        }

        public async Task<string> GetFunctionalApprover(string deviationNo)
        {
            return await _service.GetFunctionalApprover(deviationNo);
        }

        public async Task<string> GetQualityApprover(string deviationNo)
        {
            return await _service.GetQualityApprover(deviationNo);
        }
    }
}