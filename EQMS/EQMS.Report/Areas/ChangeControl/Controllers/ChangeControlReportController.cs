using EQMS.Report.Areas.ChangeControl.Data;
using EQMS.Report.Models;
using EQMS.Services.Common;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using System;
using System.Web.Mvc;

namespace EQMS.Report.Areas.ChangeControl.Controllers
{
    public class ChangeControlReportController : Controller
    {
        private readonly ILogError _logger = new LogError();
        ChangeControlData _service = new ChangeControlData();
        private readonly CommonServices _commonservice = new CommonServices();


        //public ActionResult ChangeRaised(string q)
        //{
        //    try
        //    {
        //        q = _commonservice.Decrypt(q);
        //        ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

        //        LocalReport localReport = new LocalReport();
        //        localReport.ReportPath = Server.MapPath("~/Areas/ChangeControl/Reports/ChangeRaisedReport.rdlc");

        //        ReportDataSource reportDataSource = new ReportDataSource();
        //        reportDataSource.Name = "ReportHeader";
        //        reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
        //        localReport.DataSources.Add(reportDataSource);

        //        ReportDataSource reportDataSource2 = new ReportDataSource();
        //        reportDataSource2.Name = "CC_RAISE";
        //        reportDataSource2.Value = _service.GetCcRaise(reportParams.RAISE_NO);
        //        localReport.DataSources.Add(reportDataSource2);

        //        string reportType = "pdf"; //reportParameters.REPORT_EXTENSION;
        //        (byte[] renderedBytes, string mimeType) = localReport.RenderReport(reportType);
        //        return new FileContentResult(renderedBytes, mimeType);
        //    }
        //    catch (Exception exp)
        //    {
        //        _logger.Error(Server, exp);
        //        return Content("<h1>Something Went Wrong!</h1>");
        //    }
        //}

        //public ActionResult ChangeReview(string q)
        //{
        //    try
        //    {
        //        q = _commonservice.Decrypt(q);
        //        ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

        //        LocalReport localReport = new LocalReport();
        //        localReport.ReportPath = Server.MapPath("~/Areas/ChangeControl/Reports/ChangeReviewReport.rdlc");

        //        ReportDataSource reportDataSource = new ReportDataSource();
        //        reportDataSource.Name = "ReportHeader";
        //        reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
        //        localReport.DataSources.Add(reportDataSource);

        //        ReportDataSource reportDataSource2 = new ReportDataSource();
        //        reportDataSource2.Name = "CC_RAISE";
        //        reportDataSource2.Value = _service.GetCcRaise(reportParams.RAISE_NO);
        //        localReport.DataSources.Add(reportDataSource2);

        //        ReportDataSource reportDataSource3 = new ReportDataSource();
        //        reportDataSource3.Name = "CC_REVIEW";
        //        reportDataSource3.Value = _service.GetChangeReview(reportParams.RAISE_NO);
        //        localReport.DataSources.Add(reportDataSource3);

        //        string reportType = "pdf"; //reportParameters.REPORT_EXTENSION;
        //        (byte[] renderedBytes, string mimeType) = localReport.RenderReport(reportType);
        //        return new FileContentResult(renderedBytes, mimeType);
        //    }
        //    catch (Exception exp)
        //    {
        //        _logger.Error(Server, exp);
        //        return Content("<h1>Something Went Wrong!</h1>");
        //    }
        //}

        public ActionResult ChangeControlStatus(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/ChangeControl/Reports/ChangeControlStatusReport.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "CC_RAISE";
                reportDataSource2.Value = _service.GetCcRaise(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource2);

                ReportDataSource reportDataSource3 = new ReportDataSource();
                reportDataSource3.Name = "CC_REVIEW";
                reportDataSource3.Value = _service.GetChangeReview(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource3);

                ReportDataSource reportDataSource4 = new ReportDataSource();
                reportDataSource4.Name = "IMPACT_ASSESSMENT";
                reportDataSource4.Value = _service.ImpactAssessment(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource4);

                ReportDataSource reportDataSource12 = new ReportDataSource();
                reportDataSource12.Name = "CC_Impact_Assessors";
                reportDataSource12.Value = _service.ImpactAssessors(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource12);

                ReportDataSource reportDataSource5 = new ReportDataSource();
                reportDataSource5.Name = "CHANGE_PLAN";
                reportDataSource5.Value = _service.ChangePlan(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource5);

                ReportDataSource reportDataSource6 = new ReportDataSource();
                reportDataSource6.Name = "CHANGE_PLAN_SUMMARY";
                reportDataSource6.Value = _service.ChangePlanSummary(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource6);

                ReportDataSource reportDataSource7 = new ReportDataSource();
                reportDataSource7.Name = "CHANGE_PLAN_FUNC_APPROVAL";
                reportDataSource7.Value = _service.ChangePlanFuncApproval(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource7);

                ReportDataSource reportDataSource8 = new ReportDataSource();
                reportDataSource8.Name = "CHANGE_PLAN_QUALITY_APPROVAL";
                reportDataSource8.Value = _service.ChangePlanQualityApproval(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource8);

                ReportDataSource reportDataSource9 = new ReportDataSource();
                reportDataSource9.Name = "IMPLEMENTATION";
                reportDataSource9.Value = _service.Implementation(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource9);

                ReportDataSource reportDataSource10 = new ReportDataSource();
                reportDataSource10.Name = "IMPLEMENTATION_STATUS";
                reportDataSource10.Value = _service.ImplementationStatus(reportParams.RAISE_NO, reportParams.REPORT_ID);
                localReport.DataSources.Add(reportDataSource10);

                ReportDataSource reportDataSource11 = new ReportDataSource();
                reportDataSource11.Name = "QUALITY_APPROVAL";
                reportDataSource11.Value = _service.QualityApproval(reportParams.RAISE_NO, reportParams.REPORT_ID);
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