using EQMS.Domain.Common;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EQMS.Web.Areas.ChangeControl.Controllers
{
    [Area("ChangeControl")]
    [Authorize]
    public class ActionStatusController : Controller
    {
        private readonly IActionStatusService _service;
        public ActionStatusController(IActionStatusService service)
        {
            _service = service;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<string> GetActions([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetActionStatus(model);
        }
    }
}
