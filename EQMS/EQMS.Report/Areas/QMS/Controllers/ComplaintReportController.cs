using EQMS.Report.Areas.QMS.Data;
using EQMS.Report.Models;
using EQMS.Services.Common;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EQMS.Report.Areas.QMS.Controllers
{
    public class ComplaintReportController : Controller
    {
        private readonly ILogError _logger = new LogError();
        ReportData _service = new ReportData();
        private readonly CommonServices _commonservice = new CommonServices();


        public ActionResult Compalint(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/QMS/Reports/ComplaintReport.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "Complaint";
                reportDataSource2.Value = _service.GetComplaint(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource2);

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

        public ActionResult InitialAssessent(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/QMS/Reports/InitialAssessmentReport.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "Complaint";
                reportDataSource2.Value = _service.GetComplaint(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource2);

                ReportDataSource reportDataSource3 = new ReportDataSource();
                reportDataSource3.Name = "InitialAssessment";
                reportDataSource3.Value = _service.GetCompaintAssessment(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource3);

                //ReportDataSource reportDataSource4 = new ReportDataSource();
                //reportDataSource4.Name = "InvestigationTeam";
                //reportDataSource4.Value = _service.GetInvestigationTeam(reportParams.COMPLAINT_NO);
                //localReport.DataSources.Add(reportDataSource4);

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

        public ActionResult InitialReview(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/QMS/Reports/InitialReview.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "Complaint";
                reportDataSource2.Value = _service.GetComplaint(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource2);

                ReportDataSource reportDataSource3 = new ReportDataSource();
                reportDataSource3.Name = "InitialAssessment";
                reportDataSource3.Value = _service.GetCompaintAssessment(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource3);

                ReportDataSource reportDataSource10 = new ReportDataSource();
                reportDataSource10.Name = "InitialReview";
                reportDataSource10.Value = _service.GetInitialReview(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource10);

                ReportDataSource reportDataSource4 = new ReportDataSource();
                reportDataSource4.Name = "InvestigationTeam";
                reportDataSource4.Value = _service.GetInvestigationTeam(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource4);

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

        public ActionResult Investigation(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/QMS/Reports/InvestigationReport.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "Complaint";
                reportDataSource2.Value = _service.GetComplaint(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource2);

                ReportDataSource reportDataSource3 = new ReportDataSource();
                reportDataSource3.Name = "InitialAssessment";
                reportDataSource3.Value = _service.GetCompaintAssessment(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource3);

                ReportDataSource reportDataSource10 = new ReportDataSource();
                reportDataSource10.Name = "InitialReview";
                reportDataSource10.Value = _service.GetInitialReview(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource10);


                ReportDataSource reportDataSource4 = new ReportDataSource();
                reportDataSource4.Name = "InvestigationTeam";
                reportDataSource4.Value = _service.GetInvestigationTeam(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource4);

                ReportDataSource reportDataSource5 = new ReportDataSource();
                reportDataSource5.Name = "Investigation";
                reportDataSource5.Value = _service.GetInvestigation(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource5);

                ReportDataSource reportDataSource11 = new ReportDataSource();
                reportDataSource11.Name = "CaPa";
                reportDataSource11.Value = _service.CaPa(reportParams.COMPLAINT_NO);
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

        public ActionResult FunctionalApproval(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/QMS/Reports/FunctionalApprovalReport.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "Complaint";
                reportDataSource2.Value = _service.GetComplaint(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource2);

                ReportDataSource reportDataSource3 = new ReportDataSource();
                reportDataSource3.Name = "InitialAssessment";
                reportDataSource3.Value = _service.GetCompaintAssessment(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource3);

                ReportDataSource reportDataSource10 = new ReportDataSource();
                reportDataSource10.Name = "InitialReview";
                reportDataSource10.Value = _service.GetInitialReview(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource10);

                ReportDataSource reportDataSource4 = new ReportDataSource();
                reportDataSource4.Name = "InvestigationTeam";
                reportDataSource4.Value = _service.GetInvestigationTeam(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource4);

                ReportDataSource reportDataSource5 = new ReportDataSource();
                reportDataSource5.Name = "Investigation";
                reportDataSource5.Value = _service.GetInvestigation(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource5);

                ReportDataSource reportDataSource11 = new ReportDataSource();
                reportDataSource11.Name = "CaPa";
                reportDataSource11.Value = _service.CaPa(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource11);

                ReportDataSource reportDataSource7 = new ReportDataSource();
                reportDataSource7.Name = "FunctionalApproval";
                reportDataSource7.Value = _service.FunctionalApproval(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource7);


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

        public ActionResult ComplaintStatus(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/QMS/Reports/ComplaintStatus.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "Complaint";
                reportDataSource2.Value = _service.GetComplaint(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource2);

                ReportDataSource reportDataSource3 = new ReportDataSource();
                reportDataSource3.Name = "InitialAssessment";
                reportDataSource3.Value = _service.GetCompaintAssessment(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource3);

                ReportDataSource reportDataSource10 = new ReportDataSource();
                reportDataSource10.Name = "InitialReview";
                reportDataSource10.Value = _service.GetInitialReview(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource10);

                ReportDataSource reportDataSource4 = new ReportDataSource();
                reportDataSource4.Name = "InvestigationTeam";
                reportDataSource4.Value = _service.GetInvestigationTeam(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource4);

                ReportDataSource reportDataSource5 = new ReportDataSource();
                reportDataSource5.Name = "Investigation";
                reportDataSource5.Value = _service.GetInvestigation(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource5);

                ReportDataSource reportDataSource11 = new ReportDataSource();
                reportDataSource11.Name = "CaPa";
                reportDataSource11.Value = _service.CaPa(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource11);

                ReportDataSource reportDataSource7 = new ReportDataSource();
                reportDataSource7.Name = "FunctionalApproval";
                reportDataSource7.Value = _service.FunctionalApproval(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource7);

                ReportDataSource reportDataSource8 = new ReportDataSource();
                reportDataSource8.Name = "QualityApproval";
                reportDataSource8.Value = _service.QualityApproval(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource8);

                ReportDataSource reportDataSource9 = new ReportDataSource();
                reportDataSource9.Name = "CapaStatus";
                reportDataSource9.Value = _service.CaPa(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource9);

                ReportDataSource reportDataSource12 = new ReportDataSource();
                reportDataSource12.Name = "CapaStatusReview";
                reportDataSource12.Value = _service.CapaStatusReview(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource12);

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
        public ActionResult QualityApproval(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/QMS/Reports/QualityApproval.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "Complaint";
                reportDataSource2.Value = _service.GetComplaint(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource2);

                ReportDataSource reportDataSource3 = new ReportDataSource();
                reportDataSource3.Name = "InitialAssessment";
                reportDataSource3.Value = _service.GetCompaintAssessment(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource3);

                ReportDataSource reportDataSource10 = new ReportDataSource();
                reportDataSource10.Name = "InitialReview";
                reportDataSource10.Value = _service.GetInitialReview(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource10);

                ReportDataSource reportDataSource4 = new ReportDataSource();
                reportDataSource4.Name = "InvestigationTeam";
                reportDataSource4.Value = _service.GetInvestigationTeam(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource4);

                ReportDataSource reportDataSource5 = new ReportDataSource();
                reportDataSource5.Name = "Investigation";
                reportDataSource5.Value = _service.GetInvestigation(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource5);

                ReportDataSource reportDataSource11 = new ReportDataSource();
                reportDataSource11.Name = "CaPa";
                reportDataSource11.Value = _service.CaPa(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource11);

                ReportDataSource reportDataSource7 = new ReportDataSource();
                reportDataSource7.Name = "FunctionalApproval";
                reportDataSource7.Value = _service.FunctionalApproval(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource7);

                ReportDataSource reportDataSource8 = new ReportDataSource();
                reportDataSource8.Name = "QualityApproval";
                reportDataSource8.Value = _service.QualityApproval(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource8);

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

        public ActionResult CapaStatusReview(string q)
        {
            try
            {
                q = _commonservice.Decrypt(q);
                ReportParams reportParams = JsonConvert.DeserializeObject<ReportParams>(q);

                LocalReport localReport = new LocalReport();
                localReport.ReportPath = Server.MapPath("~/Areas/QMS/Reports/ComplaintStatus.rdlc");

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "ReportHeader";
                reportDataSource.Value = _service.GetPageHeaderReport(reportParams);
                localReport.DataSources.Add(reportDataSource);

                ReportDataSource reportDataSource2 = new ReportDataSource();
                reportDataSource2.Name = "Complaint";
                reportDataSource2.Value = _service.GetComplaint(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource2);

                ReportDataSource reportDataSource3 = new ReportDataSource();
                reportDataSource3.Name = "InitialAssessment";
                reportDataSource3.Value = _service.GetCompaintAssessment(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource3);

                ReportDataSource reportDataSource10 = new ReportDataSource();
                reportDataSource10.Name = "InitialReview";
                reportDataSource10.Value = _service.GetInitialReview(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource10);

                ReportDataSource reportDataSource4 = new ReportDataSource();
                reportDataSource4.Name = "InvestigationTeam";
                reportDataSource4.Value = _service.GetInvestigationTeam(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource4);

                ReportDataSource reportDataSource5 = new ReportDataSource();
                reportDataSource5.Name = "Investigation";
                reportDataSource5.Value = _service.GetInvestigation(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource5);

                ReportDataSource reportDataSource11 = new ReportDataSource();
                reportDataSource11.Name = "CaPa";
                reportDataSource11.Value = _service.CaPa(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource11);

                ReportDataSource reportDataSource7 = new ReportDataSource();
                reportDataSource7.Name = "FunctionalApproval";
                reportDataSource7.Value = _service.FunctionalApproval(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource7);

                ReportDataSource reportDataSource8 = new ReportDataSource();
                reportDataSource8.Name = "QualityApproval";
                reportDataSource8.Value = _service.QualityApproval(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource8);

                ReportDataSource reportDataSource9 = new ReportDataSource();
                reportDataSource9.Name = "CapaStatus";
                reportDataSource9.Value = _service.CaPa(reportParams.COMPLAINT_NO);
                localReport.DataSources.Add(reportDataSource9);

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