using EQMS.Domain.Common;
using EQMS.Domain.ViewModels.Security;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.Security;
using EQMS.Utility.Static;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EQMS.Web.Areas.Deviation.Controllers
{
    [Area("Deviation")]
    [Authorize]
    public class ReportController : Controller
    {
        private readonly IReportConfigurationService _reportConfigurationService;
        private readonly ICommonServices _commonService;
        private readonly IHostEnvironment _hostManager;
        private readonly IConfiguration _configuration;

        public ReportController(IReportConfigurationService reportConfigurationService,
            ICommonServices commonServices,
            IHostEnvironment hostEnvironment,
            IConfiguration configuration)
        {
            _reportConfigurationService = reportConfigurationService;
            _commonService = commonServices;
            _hostManager = hostEnvironment;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GenerateReport(ReportParams reportParameters)
        {
            var host = HttpContext.Request.Host.Host;
            var releaseIp = _configuration.GetSection("ReportUrl").GetValue<string>("Release");

            string ReportUrl = _hostManager.IsDevelopment() == true ?
                _configuration.GetSection("ReportUrl").GetValue<string>("Development") :
                releaseIp.Contains(host) ? releaseIp :
                _configuration.GetSection("ReportUrl").GetValue<string>("ReleaseLan");

            //reportParameters.USER_NAME = User.GetUserName();
            reportParameters.SECRET_KEY = CodeConstants.Report_Secret_Key;

            string q = JsonSerializer.Serialize<ReportParams>(reportParameters);
            q = _commonService.Encrypt(q);

            string Url = ReportUrl;

            if (reportParameters.REPORT_ID > 0)
            {
                Url = ReportUrl + "DeviationReport/DeviationStatus?q=" + q;
            }

            return Redirect(Url);
        }

        [HttpPost]
        public string IsReportPermitted([FromBody] ReportPermission report)
        {
            List<ReportPermission> reportPermissions = JsonSerializer.Deserialize<List<ReportPermission>>(HttpContext.Session.GetString(ClaimsType.ReportPermission));

            return JsonSerializer.Serialize(_reportConfigurationService.IsReportPermitted(report.REPORT_ID, reportPermissions));
        }
    }
}