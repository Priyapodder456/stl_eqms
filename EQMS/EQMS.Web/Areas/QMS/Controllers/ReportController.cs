using EQMS.Domain.Common;
using EQMS.Domain.ViewModels.Security;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.Security;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EQMS.Web.Areas.QMS.Controllers
{
    [Area("QMS")]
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

        public async Task<IActionResult> Index()
        {
            int User_id = Convert.ToInt32(User.GetUserId());
            int Comp_id = User.GetComapanyId();

            List<ReportPermission> reportData = await _reportConfigurationService.LoadReportPermissionData(Comp_id, User_id);
            ViewBag.IsDepotUser = User.GetUserRole().Contains("Depot User") == true ? "true" : "false";
            ViewBag.DepotCode = User.GetDepotCode();
            reportData = reportData.Where(x => x.MENU_ACTION == "Index"
                && x.MENU_NAME == "EQMS-Report")
                .OrderBy(x => x.ORDER_BY_SLNO).ToList();

            foreach (ReportPermission reportDataSpecify in reportData)
            {
                reportDataSpecify.ReportIdEncrypt = _commonService.Encrypt(reportDataSpecify.REPORT_ID.ToString());
            }
            return View(reportData);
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

            string Url = reportParameters.REPORT_ID switch
            {
                1 => ReportUrl + "ComplaintReport/Compalint?q=" + q,
                2 => ReportUrl + "ComplaintReport/InitialAssessent?q=" + q,
                3 => ReportUrl + "ComplaintReport/Investigation?q=" + q,
                //4 => ReportUrl + "ComplaintReport/ReviewInvestigation?q=" + q,
                5 => ReportUrl + "ComplaintReport/FunctionalApproval?q=" + q,
                6 => ReportUrl + "ComplaintReport/QualityApproval?q=" + q,
                7 => ReportUrl + "ComplaintReport/ComplaintStatus?q=" + q,
                8 => ReportUrl + "ComplaintReport/InitialReview?q=" + q,
                9 => ReportUrl + "ComplaintReport/CapaStatusReview?q=" + q,
                _ => ReportUrl
            };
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