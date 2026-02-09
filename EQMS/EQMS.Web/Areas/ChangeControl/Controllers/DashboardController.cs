using EQMS.Domain.ViewModels;
using EQMS.Domain.ViewModels.Security;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EQMS.Web.Areas.ChangeControl.Controllers
{
    [Area("ChangeControl")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ICCDashBoardService _service;

        public DashboardController(ICCDashBoardService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var menus = new List<PermittedMenu>();
            string permissions = HttpContext.Session.GetString("RolePermission");
            if (permissions != null)
            {
                menus = JsonSerializer.Deserialize<MenuDistribution>(permissions)?.PermittedMenus?
                        .Where(e => e.MODULE_ID == 3).ToList();
            }

            var userId = Convert.ToInt32(User.GetUserId());
            var model = _service.GetStatistics(menus, userId);
            return View(model);
        }
    }
}
