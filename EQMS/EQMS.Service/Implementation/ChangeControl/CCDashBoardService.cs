using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels;
using EQMS.Domain.ViewModels.Security;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.ChangeControl;

namespace EQMS.Service.Implementation.ChangeControl
{
    public class CCDashBoardService : ICCDashBoardService
    {
        private EQMSDbContext _context;
        private readonly ICommonServices _commonService;
        public CCDashBoardService(EQMSDbContext _dbContext, ICommonServices commonService)
        {
            _context = _dbContext;
            _commonService = commonService;
        }

        #region With User
        private (int, int) GetRaiseStats(int userId)
        {
            var submitted = _context.CC_RAISEs
                    .Where(e => e.IS_SUBMIT == "Y" && e.RISER_ID == userId)
                    .Count();

            var draft = _context.CC_RAISEs
                    .Where(e => e.IS_SUBMIT == "N" && e.RISER_ID == userId)
                    .Count();

            return (draft, submitted);
        }

        private (int, int, int) GetReviewOfChangeStats(int userId)
        {
            var pendingQuery = @"SELECT count(*) PENDING
              FROM CC_RAISE
             WHERE     REVIEWER_ID = :param1
                   AND IS_SUBMIT = 'Y'
                   AND CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                             FROM CC_REVIEW
                                            WHERE    (REVIEW_STATUS = 'Further Information Required'
                                                      AND IS_SUBMIT = 'Y')
                                                  OR REVIEW_STATUS = 'Approved'
                                                  OR REVIEW_STATUS = 'Reject-Cancelled')";


            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { userId.ToString() }));

            var submitted = _context.CC_REVIEWs
                    .Where(e => e.IS_SUBMIT == "Y" && e.REVIEWER_ID == userId)
                    .Count();

            var draft = _context.CC_REVIEWs
                    .Where(e => e.IS_SUBMIT == "N" && e.REVIEWER_ID == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetImpactAssessmentStats(int userId)
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_REVIEW A, CC_REVIEW_IMPACT_ASSESSOR B
                       WHERE     A.REVIEW_ID = B.REVIEW_ID
                             AND A.REVIEW_STATUS = 'Approved'
                             AND A.IS_SUBMIT = 'Y'
                             AND B.IMPACT_ASSESSOR_ID = :param1
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_IMPACT_ASSESSMENT
                                                        WHERE ASSESSMENT_BY = :param2))
                   + (SELECT COUNT (*)
                        FROM CC_IMPACT_ASSESSMENT A, CC_REVIEW_IMPACT_ASSESSOR B
                       WHERE     A.IS_SUBMIT = 'N'
                             AND A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND B.IMPACT_ASSESSOR_ID = :param3
                             AND A.CC_RAISE_NO IN (SELECT CC_RAISE_NO
                                                     FROM CC_CHANGE_PLAN
                                                    WHERE IS_SUBMIT = 'Y'))
                      PENDING
              FROM DUAL";


            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { userId.ToString(), userId.ToString(), userId.ToString() }));

            var submitted = _context.CC_IMPACT_ASSESSMENTs
                    .Where(e => e.IS_SUBMIT == "Y" && e.ASSESSMENT_BY == userId)
                    .Count();

            var draft = _context.CC_IMPACT_ASSESSMENTs
                    .Where(e => e.IS_SUBMIT == "N" && e.ASSESSMENT_BY == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetChangePlanStats(int userId)
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_REVIEW A,
                             CC_IMPACT_ASSESSMENT B,
                             CC_REVIEW_IMPACT_ASSESSOR C
                       WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND A.CC_RAISE_NO = C.CC_RAISE_NO
                             AND B.IS_SUBMIT = 'Y'
                             AND A.IS_SUBMIT = 'Y'
                             AND A.COORDINATOR_ID = :param1
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_CHANGE_PLAN)
                             AND (SELECT COUNT (*)
                                    FROM CC_REVIEW_IMPACT_ASSESSOR
                                   WHERE CC_RAISE_NO = A.CC_RAISE_NO) =
                                    (SELECT COUNT (*)
                                       FROM CC_IMPACT_ASSESSMENT
                                      WHERE     CC_RAISE_NO = A.CC_RAISE_NO
                                            AND IS_SUBMIT = 'Y'))
                   + (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN A, CC_REVIEW B
                       WHERE     A.IS_SUBMIT = 'N'
                             AND A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND B.COORDINATOR_ID = :param2
                             AND A.CC_RAISE_NO IN (SELECT CC_RAISE_NO
                                                     FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                                    WHERE IS_SUBMIT = 'Y'))
                      PENDING
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { userId.ToString(), userId.ToString() }));

            var submitted = _context.CC_CHANGE_PLANs
                    .Where(e => e.IS_SUBMIT == "Y" && e.PLANNED_BY == userId)
                    .Count();

            var draft = _context.CC_CHANGE_PLANs
                    .Where(e => e.IS_SUBMIT == "N" && e.PLANNED_BY == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetFuncApprovalStats(int userId)
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN A, CC_CHANGE_PLAN_FUNC_APPROVER B
                       WHERE     A.CHANGE_PLAN_ID = B.CHANGE_PLAN_ID
                             AND B.FUNCTIONAL_APPROVER_ID = :param1
                             AND A.IS_SUBMIT = 'Y'
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                                        WHERE FUNCTIONAL_APPROVER_ID =
                                                                 B.FUNCTIONAL_APPROVER_ID))
                   + (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN_FUNC_APPROVAL A,
                             CC_CHANGE_PLAN_FUNC_APPROVER B
                       WHERE     A.IS_SUBMIT = 'N'
                            AND  A.CC_RAISE_NO = B.CC_RAISE_NO
                            AND  (A.FUNCTIONAL_APPROVAL_STATUS =
                                        'Revise Impact Assessment'
                                OR A.FUNCTIONAL_APPROVAL_STATUS = 'Revise CC Plan'
                                OR A.CC_RAISE_NO IN (SELECT CC_RAISE_NO FROM CC_CHANGE_PLAN_APPROVAL WHERE IS_SUBMIT = 'Y'))
                            AND B.FUNCTIONAL_APPROVER_ID = :param2)
                      PENDING
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { userId.ToString(), userId.ToString() }));

            var submitted = _context.CC_CHANGE_PLAN_FUNC_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y" && e.FUNCTIONAL_APPROVER_ID == userId)
                    .Count();

            var draft = _context.CC_CHANGE_PLAN_FUNC_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N" && e.FUNCTIONAL_APPROVER_ID == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetChangePlanApprovalStats(int userId)
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN A,
                             CC_CHANGE_PLAN_FUNC_APPROVAL B,
                             CC_CHANGE_PLAN_FUNC_APPROVER C
                       WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND B.CC_RAISE_NO = C.CC_RAISE_NO
                             AND B.FUNCTIONAL_APPROVER_ID = C.FUNCTIONAL_APPROVER_ID
                             AND A.IS_SUBMIT = 'Y'
                             AND B.IS_SUBMIT = 'Y'
                             AND B.FUNCTIONAL_APPROVAL_STATUS = 'Approved'
                             AND A.QUALITY_APPROVER_ID = :param1
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_CHANGE_PLAN_APPROVAL)
                             AND (SELECT COUNT (*)
                                    FROM CC_CHANGE_PLAN_FUNC_APPROVER
                                   WHERE CC_RAISE_NO = A.CC_RAISE_NO) =
                                    (SELECT COUNT (*)
                                       FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                      WHERE     CC_RAISE_NO = A.CC_RAISE_NO
                                            AND IS_SUBMIT = 'Y'))
                   + (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN_APPROVAL A, CC_CHANGE_PLAN B
                       WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND A.IS_SUBMIT = 'N'
                             AND A.QUALITY_APPROVAL_STATUS <> 'Approved'
                             AND B.QUALITY_APPROVER_ID = :param2)
                      Pending
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { userId.ToString(), userId.ToString() }));

            var submitted = _context.CC_CHANGE_PLAN_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y" && e.QUALITY_APPROVER_ID == userId)
                    .Count();

            var draft = _context.CC_CHANGE_PLAN_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N" && e.QUALITY_APPROVER_ID == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetImplementationStats(int userId)
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN_APPROVAL A, CC_RAISE B, CC_REVIEW C
                       WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND A.CC_RAISE_NO = C.CC_RAISE_NO
                             AND A.IS_SUBMIT = 'Y'
                             AND A.QUALITY_APPROVAL_STATUS = 'Approved'
                             AND C.COORDINATOR_ID = :param1
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_IMPLEMENTATION))
                   + (SELECT COUNT (*)
                        FROM CC_IMPLEMENTATION A, CC_REVIEW B
                       WHERE     A.IS_SUBMIT = 'N'
                             AND A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND B.COORDINATOR_ID = :param2
                             AND A.CC_RAISE_NO IN (SELECT CC_RAISE_NO
                                                     FROM CC_QUALITY_FINAL_APPROVAL
                                                    WHERE     IS_SUBMIT = 'Y'
                                                          AND REVIEW_STATUS =
                                                                 'Review Implementation'))
                      Pending
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { userId.ToString(), userId.ToString() }));

            var submitted = _context.CC_IMPLEMENTATIONs
                    .Where(e => e.IS_SUBMIT == "Y" && e.IMPLEMENTED_BY_ID == userId)
                    .Count();

            var draft = _context.CC_IMPLEMENTATIONs
                    .Where(e => e.IS_SUBMIT == "N" && e.IMPLEMENTED_BY_ID == userId)
                    .Count();

            return (pending, submitted, draft);
        }
        private (int, int, int) GetImplementationApprovalStats(int userId)
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_IMPLEMENTATION A
                       WHERE     A.IS_SUBMIT = 'Y'
                             AND QUALITY_FINAL_APPROVER_ID = :param1
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_QUALITY_FINAL_APPROVAL))
                   + (SELECT COUNT (*)
                        FROM CC_QUALITY_FINAL_APPROVAL A, CC_IMPLEMENTATION B
                       WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND A.IS_SUBMIT = 'N'
                             AND A.REVIEW_STATUS = 'Review Implementation'
                             AND B.QUALITY_FINAL_APPROVER_ID = :param2
                             AND B.IS_SUBMIT = 'Y')
                      PENDING
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { userId.ToString(), userId.ToString() }));

            var submitted = _context.CC_QUALITY_FINAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y" && e.REVIEWER_ID == userId)
                    .Count();

            var draft = _context.CC_QUALITY_FINAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N" && e.REVIEWER_ID == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        public ChangeControlStatsVM GetStatistics(List<PermittedMenu> menus, int userId)
        {
            var model = new ChangeControlStatsVM();

            if (menus.Any(e => e.MENU_ID == 35))
                (model.RaiseDraft, model.RaiseSubmit) = GetRaiseStats(userId);
            if (menus.Any(e => e.MENU_ID == 36))
                (model.ReviewPending, model.ReviewSubmit, model.ReviewDraft) = GetReviewOfChangeStats(userId);
            if (menus.Any(e => e.MENU_ID == 37))
                (model.ImpactAssessmentPending, model.ImpactAssessmentSubmit, model.ImpactAssessmentDraft) = GetImpactAssessmentStats(userId);
            if (menus.Any(e => e.MENU_ID == 38))
                (model.ChangePlanPending, model.ChangePlanSubmit, model.ChangePlanDraft) = GetChangePlanStats(userId);
            if (menus.Any(e => e.MENU_ID == 39))
                (model.CCPlanFuncApprovalPending, model.CCPlanFuncApprovalSubmit, model.CCPlanFuncApprovalDraft) = GetFuncApprovalStats(userId);
            if (menus.Any(e => e.MENU_ID == 42))
                (model.CCPlanQaApprovalPending, model.CCPlanQaApprovalSubmit, model.CCPlanQaApprovalDraft) = GetChangePlanApprovalStats(userId);
            if (menus.Any(e => e.MENU_ID == 43))
                (model.ImplementationPending, model.ImplementationSubmit, model.ImplementationDraft) = GetImplementationStats(userId);
            if (menus.Any(e => e.MENU_ID == 44))
                (model.ImplementationApprovalPending, model.ImplementationApprovalSubmit, model.ImplementationApprovalDraft) = GetImplementationApprovalStats(userId);

            return model;
        }
        #endregion

        #region Without User
        private (int, int) GetRaiseStats()
        {
            var submitted = _context.CC_RAISEs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.CC_RAISEs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (draft, submitted);
        }

        private (int, int, int) GetReviewOfChangeStats()
        {
            var pendingQuery = @"SELECT count(*) PENDING
              FROM CC_RAISE
             WHERE IS_SUBMIT = 'Y'
                   AND CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                             FROM CC_REVIEW
                                            WHERE    (REVIEW_STATUS = 'Further Information Required'
                                                      AND IS_SUBMIT = 'Y')
                                                  OR REVIEW_STATUS = 'Approved'
                                                  OR REVIEW_STATUS = 'Reject-Cancelled')";


            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { }));

            var submitted = _context.CC_REVIEWs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.CC_REVIEWs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetImpactAssessmentStats()
        {
            var pendingQuery = @"SELECT (SELECT COUNT (*)
                        FROM CC_REVIEW A
                       WHERE     A.REVIEW_STATUS = 'Approved'
                             AND A.IS_SUBMIT = 'Y'
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_IMPACT_ASSESSMENT))
                   + (SELECT COUNT (*)
                        FROM CC_IMPACT_ASSESSMENT A
                       WHERE     A.IS_SUBMIT = 'N'
                             AND A.CC_RAISE_NO IN (SELECT CC_RAISE_NO
                                                     FROM CC_CHANGE_PLAN
                                                    WHERE IS_SUBMIT = 'Y'))
                      PENDING
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { }));

            var submitted = _context.CC_IMPACT_ASSESSMENTs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.CC_IMPACT_ASSESSMENTs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetChangePlanStats()
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_REVIEW A,
                             CC_IMPACT_ASSESSMENT B,
                             CC_REVIEW_IMPACT_ASSESSOR C
                       WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND A.CC_RAISE_NO = C.CC_RAISE_NO
                             AND B.IS_SUBMIT = 'Y'
                             AND A.IS_SUBMIT = 'Y'
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_CHANGE_PLAN)
                             AND (SELECT COUNT (*)
                                    FROM CC_REVIEW_IMPACT_ASSESSOR
                                   WHERE CC_RAISE_NO = A.CC_RAISE_NO) =
                                    (SELECT COUNT (*)
                                       FROM CC_IMPACT_ASSESSMENT
                                      WHERE     CC_RAISE_NO = A.CC_RAISE_NO
                                            AND IS_SUBMIT = 'Y'))
                   + (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN A
                       WHERE     A.IS_SUBMIT = 'N'
                             AND A.CC_RAISE_NO IN (SELECT CC_RAISE_NO
                                                     FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                                    WHERE IS_SUBMIT = 'Y'))
                      PENDING
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { }));

            var submitted = _context.CC_CHANGE_PLANs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.CC_CHANGE_PLANs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetFuncApprovalStats()
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN A, CC_CHANGE_PLAN_FUNC_APPROVER B
                       WHERE     A.CHANGE_PLAN_ID = B.CHANGE_PLAN_ID
                             AND A.IS_SUBMIT = 'Y'
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                                        WHERE FUNCTIONAL_APPROVER_ID =
                                                                 B.FUNCTIONAL_APPROVER_ID))
                   + (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN_FUNC_APPROVAL A,
                             CC_CHANGE_PLAN_FUNC_APPROVER B
                       WHERE     A.IS_SUBMIT = 'N'
                            AND  A.CC_RAISE_NO = B.CC_RAISE_NO
                            AND  (A.FUNCTIONAL_APPROVAL_STATUS =
                                        'Revise Impact Assessment'
                                OR A.FUNCTIONAL_APPROVAL_STATUS = 'Revise CC Plan'
                                OR A.CC_RAISE_NO IN (SELECT CC_RAISE_NO FROM CC_CHANGE_PLAN_APPROVAL WHERE IS_SUBMIT = 'Y')))
                      PENDING
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { }));

            var submitted = _context.CC_CHANGE_PLAN_FUNC_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.CC_CHANGE_PLAN_FUNC_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetChangePlanApprovalStats()
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN A,
                             CC_CHANGE_PLAN_FUNC_APPROVAL B,
                             CC_CHANGE_PLAN_FUNC_APPROVER C
                       WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND B.CC_RAISE_NO = C.CC_RAISE_NO
                             AND B.FUNCTIONAL_APPROVER_ID = C.FUNCTIONAL_APPROVER_ID
                             AND A.IS_SUBMIT = 'Y'
                             AND B.IS_SUBMIT = 'Y'
                             AND B.FUNCTIONAL_APPROVAL_STATUS = 'Approved'
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_CHANGE_PLAN_APPROVAL)
                             AND (SELECT COUNT (*)
                                    FROM CC_CHANGE_PLAN_FUNC_APPROVER
                                   WHERE CC_RAISE_NO = A.CC_RAISE_NO) =
                                    (SELECT COUNT (*)
                                       FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                      WHERE     CC_RAISE_NO = A.CC_RAISE_NO
                                            AND IS_SUBMIT = 'Y'))
                   + (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN_APPROVAL A
                       WHERE    A.IS_SUBMIT = 'N'
                             AND A.QUALITY_APPROVAL_STATUS <> 'Approved')
                      Pending
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { }));

            var submitted = _context.CC_CHANGE_PLAN_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.CC_CHANGE_PLAN_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetImplementationStats()
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_CHANGE_PLAN_APPROVAL A, CC_RAISE B, CC_REVIEW C
                       WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND A.CC_RAISE_NO = C.CC_RAISE_NO
                             AND A.IS_SUBMIT = 'Y'
                             AND A.QUALITY_APPROVAL_STATUS = 'Approved'
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_IMPLEMENTATION))
                   + (SELECT COUNT (*)
                        FROM CC_IMPLEMENTATION A, CC_REVIEW B
                       WHERE     A.IS_SUBMIT = 'N'
                             AND A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND A.CC_RAISE_NO IN (SELECT CC_RAISE_NO
                                                     FROM CC_QUALITY_FINAL_APPROVAL
                                                    WHERE     IS_SUBMIT = 'Y'
                                                          AND REVIEW_STATUS =
                                                                 'Review Implementation'))
                      Pending
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { }));

            var submitted = _context.CC_IMPLEMENTATIONs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.CC_IMPLEMENTATIONs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }
        private (int, int, int) GetImplementationApprovalStats()
        {
            var pendingQuery = @"SELECT   (SELECT COUNT (*)
                        FROM CC_IMPLEMENTATION A
                       WHERE     A.IS_SUBMIT = 'Y'
                             AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                         FROM CC_QUALITY_FINAL_APPROVAL))
                   + (SELECT COUNT (*)
                        FROM CC_QUALITY_FINAL_APPROVAL A, CC_IMPLEMENTATION B
                       WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                             AND A.IS_SUBMIT = 'N'
                             AND A.REVIEW_STATUS = 'Review Implementation'
                             AND B.IS_SUBMIT = 'Y')
                      PENDING
              FROM DUAL";

            var pending = _commonService.GetMaximumNumber<int>(pendingQuery, _commonService.AddParameter(new string[] { }));

            var submitted = _context.CC_QUALITY_FINAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.CC_QUALITY_FINAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        public ChangeControlStatsVM GetStatistics(List<PermittedMenu> menus)
        {
            var model = new ChangeControlStatsVM();

            if (menus.Any(e => e.MENU_ID == 35))
                (model.RaiseDraft, model.RaiseSubmit) = GetRaiseStats();
            if (menus.Any(e => e.MENU_ID == 36))
                (model.ReviewPending, model.ReviewSubmit, model.ReviewDraft) = GetReviewOfChangeStats();
            if (menus.Any(e => e.MENU_ID == 37))
                (model.ImpactAssessmentPending, model.ImpactAssessmentSubmit, model.ImpactAssessmentDraft) = GetImpactAssessmentStats();
            if (menus.Any(e => e.MENU_ID == 38))
                (model.ChangePlanPending, model.ChangePlanSubmit, model.ChangePlanDraft) = GetChangePlanStats();
            if (menus.Any(e => e.MENU_ID == 39))
                (model.CCPlanFuncApprovalPending, model.CCPlanFuncApprovalSubmit, model.CCPlanFuncApprovalDraft) = GetFuncApprovalStats();
            if (menus.Any(e => e.MENU_ID == 42))
                (model.CCPlanQaApprovalPending, model.CCPlanQaApprovalSubmit, model.CCPlanQaApprovalDraft) = GetChangePlanApprovalStats();
            if (menus.Any(e => e.MENU_ID == 43))
                (model.ImplementationPending, model.ImplementationSubmit, model.ImplementationDraft) = GetImplementationStats();
            if (menus.Any(e => e.MENU_ID == 44))
                (model.ImplementationApprovalPending, model.ImplementationApprovalSubmit, model.ImplementationApprovalDraft) = GetImplementationApprovalStats();

            return model;
        }
        #endregion

        public List<DashboardStatsVM> GetChangeControlStats(List<PermittedMenu> menus)
        {
            var model = GetStatistics(menus);

            var data = new List<DashboardStatsVM>();

            // Add Raise stats
            if (menus.Any(e => e.MENU_ID == 35))
                data.Add(new DashboardStatsVM
                {
                    Title = "Raise Change",
                    Submitted = model.RaiseSubmit,
                    Draft = model.RaiseDraft,
                });

            // Add Review of Change stats
            if (menus.Any(e => e.MENU_ID == 36))
                data.Add(new DashboardStatsVM
                {
                    Title = "Review of Proposed Change",
                    Submitted = model.ReviewSubmit,
                    Draft = model.ReviewDraft,
                    Pending = model.ReviewPending
                });

            // Add Impact Assessment stats
            if (menus.Any(e => e.MENU_ID == 37))
                data.Add(new DashboardStatsVM
                {
                    Title = "Impact Assessment",
                    Submitted = model.ImpactAssessmentSubmit,
                    Draft = model.ImpactAssessmentDraft,
                    Pending = model.ImpactAssessmentPending
                });

            // Add Change Plan stats
            if (menus.Any(e => e.MENU_ID == 38))
                data.Add(new DashboardStatsVM
                {
                    Title = "Change Plan",
                    Submitted = model.ChangePlanSubmit,
                    Draft = model.ChangePlanDraft,
                    Pending = model.ChangePlanPending
                });

            // Add CC Plan Functional Approval stats
            if (menus.Any(e => e.MENU_ID == 39))
                data.Add(new DashboardStatsVM
                {
                    Title = "CC Plan Functional Approval",
                    Submitted = model.CCPlanFuncApprovalSubmit,
                    Draft = model.CCPlanFuncApprovalDraft,
                    Pending = model.CCPlanFuncApprovalPending
                });

            // Add CC Plan QA Approval stats
            if (menus.Any(e => e.MENU_ID == 42))
                data.Add(new DashboardStatsVM
                {
                    Title = "Quality Approval",
                    Submitted = model.CCPlanQaApprovalSubmit,
                    Draft = model.CCPlanQaApprovalDraft,
                    Pending = model.CCPlanQaApprovalPending
                });

            // Add Implementation stats
            if (menus.Any(e => e.MENU_ID == 43))
                data.Add(new DashboardStatsVM
                {
                    Title = "Implementation",
                    Submitted = model.ImplementationSubmit,
                    Draft = model.ImplementationDraft,
                    Pending = model.ImplementationPending
                });

            // Add Implementation Approval stats
            if (menus.Any(e => e.MENU_ID == 44))
                data.Add(new DashboardStatsVM
                {
                    Title = "Post-change Quality Review",
                    Submitted = model.ImplementationApprovalSubmit,
                    Draft = model.ImplementationApprovalDraft,
                    Pending = model.ImplementationApprovalPending
                });

            return data;
        }

        public List<DashboardStatsVM> GetCCStatsForHome(string siteCode)
        {
            var data = new List<DashboardStatsVM>();

            data.Add(new DashboardStatsVM
            {
                Title = "Total Raised",
                Submitted = _context.CC_RAISEs.Where(e => e.IS_SUBMIT == "Y" 
                    && (e.MANUFACTURING_SITE == siteCode || siteCode == "All"))
                .Count()
            });

            data.Add(new DashboardStatsVM
            {
                Title = "Review of Proposed Changed (Submitted)",
                Submitted = _context.CC_REVIEWs
                    .Where(e => e.IS_SUBMIT == "Y"
                        && (e.CC_RAISE_NONavigation.MANUFACTURING_SITE == siteCode || siteCode == "All"))
                    .Count()
            });

            data.Add(new DashboardStatsVM
            {
                Title = "Change Plan (Submitted)",
                Submitted = _context.CC_CHANGE_PLANs
                    .Where(e => e.IS_SUBMIT == "Y"
                        && (e.CC_RAISE_NONavigation.MANUFACTURING_SITE == siteCode || siteCode == "All"))
                    .Count()
            });

            var query = @"SELECT COUNT(DISTINCT A.CC_RAISE_NO)
                      FROM CC_CHANGE_PLAN A,
                           CC_CHANGE_PLAN_FUNC_APPROVAL B
                     WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND A.IS_SUBMIT = 'Y'
                           AND B.IS_SUBMIT = 'Y'
                           AND B.FUNCTIONAL_APPROVAL_STATUS = 'Approved'
                           
                           AND (SELECT COUNT (*)
                                  FROM CC_CHANGE_PLAN_FUNC_APPROVER
                                 WHERE CC_RAISE_NO = A.CC_RAISE_NO) =
                                  (SELECT COUNT (*)
                                     FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                    WHERE CC_RAISE_NO = A.CC_RAISE_NO AND IS_SUBMIT = 'Y')";

            data.Add(new DashboardStatsVM
            {
                Title = "Functional Approval (Submitted)",
                Submitted = _commonService.GetMaximumNumber<int>(query)
            });

            data.Add(new DashboardStatsVM
            {
                Title = "Quality Approval (Submitted)",
                Submitted = _context.CC_CHANGE_PLAN_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y"
                        && (e.CC_RAISE_NONavigation.MANUFACTURING_SITE == siteCode || siteCode == "All"))
                    .Count()
            });

            data.Add(new DashboardStatsVM
            {
                Title = "Closed (Quality Final Review Submitted)",
                Submitted = _context.CC_QUALITY_FINAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y"
                        && (e.CC_RAISE_NONavigation.MANUFACTURING_SITE == siteCode || siteCode == "All"))
                    .Count()
            });

            return data;
        }
    }
}
