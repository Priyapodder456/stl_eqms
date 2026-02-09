using EQMS.Report.Services.Common;
using System.Data;

namespace EQMS.Report.Areas.Deviation.Data
{
    public class ReportData : BaseData
    {
        public DataTable GetDeviation(string deviationNo, int reportNo)
        {
            var query = @"SELECT DEVIATION_NO,
                   FN_EMPLOYEE_NAME (RAISE_BY) RAISE_BY,
                   TITLE_OF_DEVIATION,
                   CLASSIFICATION,
                   DESCRIPTION,
                   TO_CHAR (OCCURRENCE_DATE, 'DD/MM/YYYY') OCCURRENCE_DATE,
                   TO_CHAR (RAISED_DATE, 'DD/MM/YYYY') RAISED_DATE,
                   DEVIATION_TYPE,
                   FACTORY,
                   DEPARTMENT,
                   PRODUCT_CODE,
                   QUANTITY,
                   BATCH_NO,
                   TO_CHAR (MFG_DATE, 'DD/MM/YYYY') MFG_DATE,
                   TO_CHAR (EXP_DATE, 'DD/MM/YYYY') EXP_DATE,
                   B.MANUFACTURING_SITE_NAME MANUFACTURED_BY,
                   UNIT,
                   IMMEDIATE_ACTION,
                   FN_EMPLOYEE_NAME (ASSIGNED_TO) ASSIGNED_TO,
                   SUPPLIER,
                   CONTRACT_MANUFACTURER
              FROM DV_RAISE A, MANUFACTURING_SITE_INFO B
             WHERE     A.MANUFACTURED_BY = B.MANUFACTURING_SITE_CODE
                   AND DEVIATION_NO = :param1
                   AND :param2 >= 1";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable GetInitialAssessment(string deviationNo, int reportNo)
        {
            var query = @"SELECT
                DEVIATION_NO,
                IMPACT_ASSESSMENT,
                RECOMMENDATION,
                FN_EMPLOYEE_NAME(ASSESS_BY) ASSESS_BY,
                CATEGORIZATION,
                REPEAT_OCCURRENCE,
                PREVIOUS_DEVIATION_NO,
                TO_CHAR (ASSESS_DATE, 'DD/MM/YYYY') ASSESS_DATE
            FROM DV_INITIAL_ASSESSMENT
            WHERE  DEVIATION_NO = :param1
            AND :param2 >= 2";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable GetInvestigationTeam(string deviationNo, int reportNo)
        {
            var query = @"SELECT ID,
                DEVIATION_NO,
                B.EMPLOYEE_NAME,
                B.DESIGNATION,
                B.DEPARTMENT,
                INVESTIGATOR_TYPE
            FROM DV_INVESTIGATION_TEAM A, USER_INFO B 
            WHERE A.USER_ID = B.USER_ID 
            AND DEVIATION_NO = :param1
            AND :param2 >= 2";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable GetInvestigation(string deviationNo, int reportNo)
        {
            var query = @"SELECT DEVIATION_NO,
                   INVESTIGATION_DETAILS,
                   FN_EMPLOYEE_NAME(INVESTIGATE_BY) INVESTIGATE_BY,
                   TO_CHAR(INVESTIGATION_DATE, 'DD/MM/YYYY') INVESTIGATION_DATE,
                   INVESTIGATION_FINDINGS,
                   ROOT_CAUSE_ANALYSIS,
                   RISK_ASSESSMENT,
                   FN_EMPLOYEE_NAME(QUALITY_APPROVER_ID) QUALITY_APPROVER
              FROM DV_INVESTIGATION
            WHERE  DEVIATION_NO = :param1
            AND :param2 >= 3";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable GetCapaPlan(string deviationNo, int reportNo)
        {
            var query = @"SELECT 
                DEVIATION_NO,
                ACTION,
                FN_EMPLOYEE_NAME(RESPONSIBILITY) RESPONSIBILITY,
                TO_CHAR(TARGET_DATE, 'DD/MM/YYYY') TARGET_DATE,
                REMARKS,
                STATUS,
                TO_CHAR(COMPLETION_DATE, 'DD/MM/YYYY')COMPLETION_DATE,
                TYPE
            FROM DV_CAPA_PLAN
            WHERE  DEVIATION_NO = :param1
            AND :param2 >= 3";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable GetFunctionalApprover(string deviationNo, int reportNo)
        {
            var query = @"SELECT A.DEVIATION_NO,
                   FN_EMPLOYEE_NAME(A.APPROVER_ID) APPROVER_NAME,
                   B.DESIGNATION,
                   B.DEPARTMENT
              FROM DV_FUNCTIONAL_APPROVER A,
              USER_INFO B
              WHERE A.APPROVER_ID = B.USER_ID
            AND DEVIATION_NO = :param1
            AND :param2 >= 3";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }


        public DataTable GetFunctionalApproval(string deviationNo, int reportNo)
        {
            var query = @"SELECT DEVIATION_NO,
                   COMMENTS,
                   STATUS,
                   FN_EMPLOYEE_NAME(APPROVED_BY) APPROVED_BY,
                   TO_CHAR(APPROVE_DATE, 'DD/MM/YYYY') APPROVE_DATE
              FROM DV_FUNCTIONAL_APPROVAL
            WHERE  DEVIATION_NO = :param1
            AND :param2 >= 4";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable GetQAApproval(string deviationNo, int reportNo)
        {
            var query = @"SELECT DEVIATION_NO,
                   COMMENTS,
                   STATUS,
                   FN_EMPLOYEE_NAME(APPROVED_BY) APPROVED_BY,
                   TO_CHAR(APPROVE_DATE, 'DD/MM/YYYY') APPROVED_DATE
              FROM DV_QUALITY_APPROVAL
            WHERE  DEVIATION_NO = :param1
            AND :param2 >= 5";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }


        public DataTable GetCapaExecution(string deviationNo, int reportNo)
        {
            var query = @"SELECT DEVIATION_NO,
                   FN_EMPLOYEE_NAME (FINAL_REVIWER_ID) FINAL_REVIWER,
                   FN_EMPLOYEE_NAME (UPDATED_BY) UPDATED_BY,
                   TO_CHAR (UPDATED_DATE, 'DD/MM/YYYY') UPDATED_DATE
              FROM DV_CAPA_EXECUTION
            WHERE  DEVIATION_NO = :param1
            AND :param2 >= 6";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable GetQAFinalApproval(string deviationNo, int reportNo)
        {
            var query = @"SELECT DEVIATION_NO,
                   FN_EMPLOYEE_NAME(APPROVED_BY)APPROVED_BY,
                   TO_CHAR(APPROVED_DATE, 'DD/MM/YYYY')APPROVED_DATE,
                   STATUS,
                   COMMENTS
              FROM DV_QA_FINAL_REVIEW
            WHERE  DEVIATION_NO = :param1
            AND :param2 >= 7";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { deviationNo, reportNo.ToString() }));

            return dt;
        }
    }
}
