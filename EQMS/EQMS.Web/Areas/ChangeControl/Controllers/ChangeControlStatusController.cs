using EQMS.Domain.Common;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Service.Interface.QMS;
using EQMS.Utility;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EQMS.Web.Areas.ChangeControl.Controllers
{
    [Area("ChangeControl")]
    [Authorize]
    public class ChangeControlStatusController : Controller
    {
        private readonly IChangeControlStatusService _service;
        private readonly ILogError _logger;

        public ChangeControlStatusController(IChangeControlStatusService service)
        {
            _service = service;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<string> GetCCRecords()
        {
            return await _service.GetCCRecords();
        }

        public async Task<string> Search([FromBody] ReportParams model)
        {
            return await _service.Search(model);
        }
    }
}
