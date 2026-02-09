using EQMS.Report.Services.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using static EQMS.Report.Datasets.ComplaintDataSet;

namespace EQMS.Report.Areas.QMS.Data
{
    public class ReportData: BaseData
    {
        public DataTable GetComplaint(string complaintNo)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                TO_CHAR (A.COMPLAINT_DATE, 'DD/MM/YYYY') COMPLAINT_DATE,
                A.TITLE_OF_COMPLAINT,
                TO_CHAR (A.COMPLAINT_RECEIVE_DATE, 'DD/MM/YYYY')
                    COMPLAINT_RECEIVE_DATE,
                'Code: ' || PRODUCT_CODE || '; Name: ' || B.SKU_NAME PRODUCT,
                B.PACK_SIZE,
                A.BATCH_NO,
                A.COMPLAINT_RECEIVE_FROM,
                A.COMPLAINT_DETAILS,
                C.NATURE_OF_COMPLAINT_NAME NATURE_OF_COMPLAINT,
                D.MANUFACTURING_SITE_NAME MANUFACTURING_SITE,
                FN_EMPLOYEE_NAME(A.RAISE_BY) RAISE_BY
            FROM CUSTOMER_COMPLAINT A,
                PRODUCT_INFO B,
                NATURE_OF_COMPLAINT_INFO C,
                MANUFACTURING_SITE_INFO D
            WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                AND A.COMPLAINT_NO = :param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));

            return dt;
        }
        
        public DataTable GetCompaintAssessment(string complaintNo)
        {
            var query = @"SELECT TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') ASSESMENT_DATE,
                   COMPLAINT_NO,
                   COMMENTS,
                   STATUS,
                   IS_SUBMIT,
                   ASSESMENT_COMMENT,
                   COMPLAINT_CATEGORY,
                   IMMEDIATE_ACTION,
                   FN_EMPLOYEE_NAME(ASSESMENT_BY) ASSESMENT_BY,
                   FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY
              FROM COMPLAINT_REVIEW_ASSESMENT
              WHERE COMPLAINT_NO = :param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));

            return dt;
        }

        public DataTable GetInitialReview(string complaintNO)
        {
            var query = @"SELECT TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') REVIEWED_DATE,
                        STATUS,
                        TO_CHAR(START_DATE, 'DD/MM/YYYY')START_DATE,
                        TO_CHAR(END_DATE, 'DD/MM/YYYY')END_DATE,
                        FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY,
                        COMMENTS
                FROM COMPLAINT_REVIEW
                WHERE COMPLAINT_NO = :param1";
            /*@"SELECT * FROM COMPLAINT_REVIEW WHERE COMPLAINT_NO = :param1";*/
            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNO }));
            return dt;
        }

        public DataTable GetInvestigationTeam(string complaintNo)
        {
            var query = @"SELECT COMPLAINT_NO,
                   A.USER_ID,
                   INVESTIGATOR_TYPE,
                   B.EMPLOYEE_NAME,
                   B.EMPLOYEE_ID,
                   B.DESIGNATION,
                   B.DEPARTMENT
              FROM COMPLAINT_INVESTIGATOR A, USER_INFO B
             WHERE ACTIVE = 'Y'
             AND A.USER_ID = B.USER_ID
             AND A.COMPLAINT_NO = :param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));

            return dt;
        }

        public DataTable GetInvestigation(string complaintNo)
        {
            var query = @"SELECT TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') ENTRY_DATE,
                COMPLAINT_NO,
                INVESTIGATION_DETAILS,
                ROOT_CAUSE,
                RISK_ASSESSMENT,
                FN_EMPLOYEE_NAME(INVESTIGATED_BY) INVESTIGATED_BY,
                IS_SUBMIT,
                TO_CHAR(SUBMIT_DATE, 'DD/MM/YYYY') INVESTIGATED_DATE,
                INVESTIGATION_RESULT
            FROM COMPLAINT_INVESTIGATION
            WHERE COMPLAINT_NO = :param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));

            return dt;
        }

        public DataTable GetReviewInvestigation(string complaintNo)
        {
            var query = @"SELECT ID,
                   TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') REVIEWED_DATE,
                   COMPLAINT_NO,
                   COMMENTS,
                   STATUS,
                   START_DATE,
                   END_DATE,
                   FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY,
                   IS_SUBMIT
              FROM REVIEW_INVESTIGATION
              WHERE COMPLAINT_NO = :param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));

            return dt;
        }

        public DataTable FunctionalApproval(string complaintNo)
        {
            var query = @"SELECT ID,
                   TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') APPROVED_DATE,
                   COMPLAINT_NO,
                   COMMENTS,
                   STATUS,
                   FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY,
                   IS_SUBMIT
              FROM FUNCTIONAL_APPROVAL
              WHERE COMPLAINT_NO = :param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));

            return dt;
        }

        public DataTable QualityApproval(string complaintNo)
        {
            var query = @"SELECT ID,
                   TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') REVIEWED_DATE,
                   COMPLAINT_NO,
                   COMMENTS,
                   STATUS,
                   FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY,
                   IS_SUBMIT
              FROM QUALITY_APROVAL
              WHERE COMPLAINT_NO = :param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));

            return dt;
        }

        public DataTable CaPa(string complaintNo)
        {
            var query = @"SELECT 
                   ID,
                   COMPLAINT_NO,
                   INVESTIGATION_ID,
                   ACTION,
                   FN_EMPLOYEE_NAME(RESPONSIBILITY) RESPONSIBILITY,
                   TO_CHAR(TARGET_DATE, 'DD/MM/YYYY') TARGET_DATE,
                   CASE WHEN TYPE ='pa' THEN 'Preventive Action' ELSE 'Corrective Action' END TYPE,
                   STATUS,
                   REVIEW_COMMENT,
                   TO_CHAR(CLOSER_DATE, 'DD/MM/YYYY') CLOSER_DATE,
                   REMARKS,
                   TO_CHAR(UPDATED_DATE, 'DD/MM/YYYY') UPDATED_DATE,
                   FN_EMPLOYEE_NAME(UPDATED_BY) UPDATED_BY,
                   IS_SUBMIT
            FROM CA_PA WHERE COMPLAINT_NO = :param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));
            return dt;
        }

        public DataTable CapaStatus(string complaintNo)
        {
            var query = @"SELECT ID,
                   COMPLAINT_NO,
                   CA_REVIEW_COMMENT,
                   CA_STATUS,
                   CA_REMARKS,
                   TO_CHAR(CA_CLOSER_DATE, 'DD/MM/YYYY') CA_CLOSER_DATE,
                   FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY_NAME,
                   TO_CHAR(REVIEWED_DATE, 'DD/MM/YYYY') REVIEWED_DATE,
                   IS_SUBMIT,
                   PA_REVIEW_COMMENT,
                   PA_STATUS,
                   PA_REMARKS,
                   TO_CHAR(PA_CLOSER_DATE, 'DD/MM/YYYY') PA_CLOSER_DATE
              FROM CAPA_STATUS_REVIEW
               WHERE COMPLAINT_NO=:param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));
            return dt;
        }

        public DataTable CapaStatusReview(string complaintNo)
        {
            var query = @"SELECT ID,
                   COMPLAINT_NO,
                   IS_SUBMIT,
                   FN_EMPLOYEE_NAME(UPDATED_BY) REVIEWED_BY_NAME,
                   TO_CHAR(UPDATED_DATE, 'DD/MM/YYYY') REVIEWED_DATE
              FROM CAPA_STATUS_REVIEW
              WHERE COMPLAINT_NO = :param1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { complaintNo }));
            return dt;
        }
    }
}