using EQMS.Domain.Common;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.Security;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EQMS.Web.Areas.ChangeControl.Controllers
{
    [Area("ChangeControl")]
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

            reportParameters.USER_NAME = User.GetUserName();
            reportParameters.SECRET_KEY = CodeConstants.Report_Secret_Key;
            //reportParameters.COMPANY_ID = User.GetComapanyId();
            //reportParameters.UNIT_ID = reportParameters.UNIT_ID;
            //reportParameters.REPORT_ID = Convert.ToInt32(_commonService.Decrypt(ReportId.ToString()));

            //reportParameters.REPORT_EXTENSION = "pdf";
            //reportParameters.REPORT_ID = ReportId;
            string q = JsonSerializer.Serialize<ReportParams>(reportParameters);
            q = _commonService.Encrypt(q);

            //string Url = reportParameters.REPORT_ID switch
            //{
            //    10 => ReportUrl + "ChangeControl/ChangeControlReport/ChangeRaised?q=" + q,
            //    11 => ReportUrl + "ChangeControl/ChangeControlReport/ChangeReview?q=" + q,
            //    17 => ReportUrl + "ChangeControl/ChangeControlReport/ChangeControlStatus?q=" + q,
            //    _ => ReportUrl
            //};

            string Url = ReportUrl + "ChangeControl/ChangeControlReport/ChangeControlStatus?q=" + q;
            return Redirect(Url);
        }
    }
}
