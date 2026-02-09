using EQMS.Report.Services.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace EQMS.Report.Areas.ChangeControl.Data
{
    public class ChangeControlData: BaseData
    {
        public DataTable GetCcRaise(string raiseNo, int reportNo)
        {
            var query = @"SELECT CC_RAISE_ID,
                   CC_RAISE_NO,
                   TO_CHAR (CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE,
                   CC_TITLE,
                   B.MANUFACTURING_SITE_NAME MANUFACTURING_SITE,
                   LOCATION_OF_CHANGE,
                   PRODUCT,
                   TYPE_OF_CHANGE,
                   NATURE_OF_CHANGE,
                   DESCRIPTION_OF_THE_CHANGE,
                   JUSTIFICATION_OF_CHANGS,
                   MILESTONE,
                   FN_EMPLOYEE_NAME (RISER_ID) RAISED_BY
              FROM CC_RAISE A, MANUFACTURING_SITE_INFO B
             WHERE     A.MANUFACTURING_SITE = B.MANUFACTURING_SITE_CODE
                   AND CC_RAISE_NO = :param1
                   AND :param2 >= 10";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable GetChangeReview(string raiseNo, int reportNo)
        {
            var query = @"SELECT REVIEW_ID,
                        TO_CHAR(REVIEW_DATE, 'DD/MM/YYYY') REVIEW_DATE,
                        REVIEW_COMMENT,
                        REVIEW_STATUS,
                        FN_EMPLOYEE_NAME(REVIEWER_ID) REVIEWER,
                        FN_EMPLOYEE_NAME(COORDINATOR_ID) COORDINATOR
                        FROM CC_REVIEW
                        WHERE CC_RAISE_NO = :param1
                        AND :param2 >= 11";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable ImpactAssessment(string raiseNo, int reportNo)
        {
            var query = @"SELECT TO_CHAR(IMPACT_ASSESSMENT_DATE, 'DD/MM/YYYY') ASSESSMENT_DATE, 
                            RISK_ASSESSMENT,
                            FN_EMPLOYEE_NAME(ASSESSMENT_BY) ASSESSMENT_BY
                        FROM CC_IMPACT_ASSESSMENT
                        WHERE CC_RAISE_NO = :param1
                        AND :param2 >= 12";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable ImpactAssessors(string raiseNo, int reportNo)
        {
            var query = @"SELECT IMPACT_ASSESSOR_ID,
           CC_RAISE_NO,
           B.EMPLOYEE_NAME,
           B.EMAIL,
           B.DESIGNATION
      FROM CC_REVIEW_IMPACT_ASSESSOR A, USER_INFO B
      WHERE A.IMPACT_ASSESSOR_ID = B.USER_ID
      AND CC_RAISE_NO = :param1
      AND :param2 >= 11";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));
            return dt;
        }

        public DataTable ChangePlan(string raiseNo, int reportNo)
        {
            var query = @"SELECT TO_CHAR(CHANGE_PLAN_DATE,'DD/MM/YYYY') CHANGE_PLAN_DATE,
                            RISK_ASSESSMENT_COMMENT,
                            FN_EMPLOYEE_NAME(QUALITY_APPROVER_ID) QUALITY_APPROVER,
                            TO_CHAR(ACTION_COMPLETION_DATE, 'DD/MM/YYYY') ACTION_COMPLETION_DATE,
                            FN_EMPLOYEE_NAME(PLANNED_BY) PLANNED_BY
                        FROM CC_CHANGE_PLAN
                        WHERE CC_RAISE_NO = :param1
                        AND :param2 >= 13";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable ChangePlanSummary(string raiseNo, int reportNo)
        {
            var query = @"SELECT ACTION,
                            FN_EMPLOYEE_NAME(RESPONSIBILITY)RESPONSIBILITY,
                            TO_CHAR(TARGET_DATE, 'DD/MM/YYYY') TARGET_DATE
                        FROM CC_CHANGE_PLAN_ACTION_SUMMARY
                        WHERE CC_RAISE_NO = :param1
                        AND :param2 >= 13";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable ChangePlanFuncApproval(string raiseNo, int reportNo)
        {
            var query = @"SELECT TO_CHAR(CHANGE_PLAN_FUC_APPROVAL_DATE, 'DD/MM/YYYY') APPROVAL_DATE,
                            FN_EMPLOYEE_NAME(FUNCTIONAL_APPROVER_ID) APPROVER,
                            FUNCTIONAL_APPROVAL_STATUS APPROVAL_STATUS,
                            FUNCTIONAL_APPROVAL_COMMENT  APPROVAL_COMMENT
                        FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                        WHERE CC_RAISE_NO = :param1
                        AND :param2 >= 14";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable ChangePlanQualityApproval(string raiseNo, int reportNo)
        {
            var query = @"SELECT TO_CHAR(CHANGE_PLAN_APPROVAL_DATE, 'DD/MM/YYYY') APPROVAL_DATE,
                            FN_EMPLOYEE_NAME(QUALITY_APPROVER_ID) APPROVER,
                            QUALITY_APPROVAL_STATUS APPROVAL_STATUS,
                            QUALITY_APPROVAL_COMMENT  APPROVAL_COMMENT
                        FROM CC_CHANGE_PLAN_APPROVAL
                        WHERE CC_RAISE_NO = :param1
                        AND :param2 >= 15";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable Implementation(string raiseNo, int reportNo)
        {
            var query = @"SELECT TO_CHAR(IMPLEMENTATION_DATE, 'DD/MM/YYYY') IMPLEMENTATION_DATE,
                            FN_EMPLOYEE_NAME(QUALITY_FINAL_APPROVER_ID) QUALITY_APPROVER,
                            FN_EMPLOYEE_NAME(IMPLEMENTED_BY_ID) IMPLEMENTED_BY
                        FROM CC_IMPLEMENTATION
                        WHERE CC_RAISE_NO = :param1
                        AND :param2 >= 16";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable ImplementationStatus(string raiseNo, int reportNo)
        {
            var query = @"SELECT A.ACTION,
                   FN_EMPLOYEE_NAME (A.RESPONSIBILITY) RESPONSIBILITY,
                   B.STATUS,
                   B.REMARKS,
                   TO_CHAR (A.TARGET_DATE, 'DD/MM/YYYY') TARGET_DATE
              FROM CC_CHANGE_PLAN_ACTION_SUMMARY A, CC_IMPLEMENTATION_PLAN_STATUS B
             WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO(+)
                   AND A.RESPONSIBILITY = B.RESPONSIBILITY(+)
                   AND A.ACTION = B.ACTION(+)
                   AND A.CC_RAISE_NO = :param1
                   AND :param2 >= 16";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }

        public DataTable QualityApproval(string raiseNo, int reportNo)
        {
            var query = @"SELECT REVIEW_SUMMARY,
                            REVIEW_STATUS,
                            FN_EMPLOYEE_NAME(REVIEWER_ID) REVIEWER,
                            TO_CHAR(QUALITY_FINAL_APPROVAL_DATE, 'DD/MM/YYYY') REVIEW_DATE
                        FROM CC_QUALITY_FINAL_APPROVAL
                        WHERE CC_RAISE_NO = :param1
                        AND 17 = :param2";

            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { raiseNo, reportNo.ToString() }));

            return dt;
        }
    }
}