using EQMS.Domain.ViewModels;
using EQMS.Domain.ViewModels.Security;
using EQMS.Service.Interface.Deviation;
using EQMS.Web.Common;
using EQMS.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace EQMS.Web.Areas.Deviation.Controllers
{
    [Area("Deviation")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly IDVDashboardService _service;

        public DashboardController(
            IDVDashboardService service,
            ILogger<DashboardController> logger)
        {
            _logger = logger;
            _service = service;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var menus = new List<PermittedMenu>();
            string permissions = HttpContext.Session.GetString("RolePermission");
            if (permissions != null)
            {
                menus = JsonSerializer.Deserialize<MenuDistribution>(permissions)?.PermittedMenus?
                        .Where(e => e.MODULE_ID == 4).ToList();
            }

            var userId = Convert.ToInt32(User.GetUserId());
            var data = new List<DashboardStatsVM>();

            if (menus.Any(e => e.MENU_ID == 47))
                data.Add(_service.GetDeviationRaiseStats(userId));
            if (menus.Any(e => e.MENU_ID == 52))
                data.Add(await _service.GetInitialAssessmentStats(userId));
            if (menus.Any(e => e.MENU_ID == 55))
                data.Add(await _service.GetInvestigationCapa(userId));
            if (menus.Any(e => e.MENU_ID == 59))
                data.Add(await _service.GetICapaFunctionalApprovalStats(userId));
            if (menus.Any(e => e.MENU_ID == 65))
                data.Add(await _service.GetICapaQualityApprovalStats(userId));
            if (menus.Any(e => e.MENU_ID == 66))
                data.Add(await _service.GetICapaExecutionStats(userId));
            if (menus.Any(e => e.MENU_ID == 61))
                data.Add(await _service.GetIQaFinalApprovalStats(userId));

            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult PermissionRestricted()
        {
            ViewData["DefaultPage"] = "/";
            return View();
        }
    }
}