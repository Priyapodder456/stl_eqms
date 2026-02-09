using EQMS.Domain.ViewModels.Security;
using EQMS.Service.Interface.QMS;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EQMS.Web.Areas.QMS.Controllers
{
    [Area("QMS")]
    public class DashboardController : Controller
    {
        private readonly IDashBoardService _service;

        public DashboardController(IDashBoardService service)
        {
            _service = service;
        }

        [Authorize]
        public IActionResult Index()
        {
            var menus = new List<PermittedMenu>();
            string permissions = HttpContext.Session.GetString("RolePermission");
            if (permissions != null)
            {
                menus = JsonSerializer.Deserialize<MenuDistribution>(permissions)?.PermittedMenus?
                        .Where(e => e.MODULE_ID == 2).ToList();
            }
            var userId = Convert.ToInt32(User.GetUserId());
            var model = _service.GetStatistics(menus, userId);

            return View(model);
        }
    }
}
