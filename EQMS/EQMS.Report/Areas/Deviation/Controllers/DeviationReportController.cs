using EQMS.Report.Areas.ChangeControl.Data;
using EQMS.Report.Areas.Deviation.Data;
using EQMS.Report.Models;
using EQMS.Services.Common;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EQMS.Report.Areas.Deviation.Controllers
{
    public class DeviationReportController : Controller
    {
        private readonly ILogError _logger = new LogError();
        ReportData _service = new ReportData();
        private readonly CommonServices _commonservice = new CommonServices();
        public ActionResult DeviationStatus(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/Deviation/Reports/DeviationStatus.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "DeviationRaise";
                reportDataSource2.Value = _service.GetDeviation(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource2);

                ReportDataSource reportDataSource3 = new ReportDataSource();
                reportDataSource3.Name = "InitialAssessment";
                reportDataSource3.Value = _service.GetInitialAssessment(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource3);


                ReportDataSource reportDataSource4 = new ReportDataSource();
                reportDataSource4.Name = "InvestigationTeam";
                reportDataSource4.Value = _service.GetInvestigationTeam(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource4);

                ReportDataSource reportDataSource5 = new ReportDataSource();
                reportDataSource5.Name = "INVESTIGATION";
                reportDataSource5.Value = _service.GetInvestigation(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource5);

                ReportDataSource reportDataSource6 = new ReportDataSource();
                reportDataSource6.Name = "CapaPlan";
                reportDataSource6.Value = _service.GetCapaPlan(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource6);


                ReportDataSource reportDataSource7 = new ReportDataSource();
                reportDataSource7.Name = "FunctionalApprover";
                reportDataSource7.Value = _service.GetFunctionalApprover(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource7);

                ReportDataSource reportDataSource8 = new ReportDataSource();
                reportDataSource8.Name = "FunctionalApproval";
                reportDataSource8.Value = _service.GetFunctionalApproval(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource8);

                ReportDataSource reportDataSource9 = new ReportDataSource();
                reportDataSource9.Name = "QAApproval";
                reportDataSource9.Value = _service.GetQAApproval(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource9);

                ReportDataSource reportDataSource10 = new ReportDataSource();
                reportDataSource10.Name = "CapaExecution";
                reportDataSource10.Value = _service.GetCapaExecution(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource10);

                ReportDataSource reportDataSource11 = new ReportDataSource();
                reportDataSource11.Name = "QAFinalApproval";
                reportDataSource11.Value = _service.GetQAFinalApproval(reportParams.DEVIATION_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource11);

                string reportType = "pdf"; //reportParameters.REPORT_EXTENSION;
                (byte[] renderedBytes, string mimeType) = localReport.RenderReport(reportType);
                return new FileContentResult(renderedBytes, mimeType);
            }
            catch (Exception exp)
            {
                _logger.Error(Server, exp);
                return Content("<h1>Something Went Wrong!</h1>");
            }
        }
    }
}

