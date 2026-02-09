using EQMS.Domain.ViewModels;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Service.Interface.Deviation;
using EQMS.Service.Interface.QMS;
using EQMS.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EQMS.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IDashBoardService _service;
        private readonly IDVDashboardService _dvService;
        private readonly ICCDashBoardService _ccService;
        public HomeController(IDashBoardService service, IDVDashboardService dvService, ICCDashBoardService ccService, ILogger<HomeController> logger)
        {
            _logger = logger;
            _service = service;
            _dvService = dvService;
            _ccService = ccService;
        }

        [Authorize]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> GetData(string siteCode)
        {
            var data = new DashboardModel
            {
                Complaints = _service.GetComplaintStats(siteCode),
                ChangeControls = _ccService.GetCCStatsForHome(siteCode),
                Deviations = await _dvService.DeviationStatsForHome(siteCode),
            };

            return Json(data);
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