using Microsoft.AspNetCore.Mvc;

namespace EQMS.Web.Areas.Security.Controllers
{
    public class SecurityReportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}