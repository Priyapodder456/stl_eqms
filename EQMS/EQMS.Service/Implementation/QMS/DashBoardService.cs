using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels;
using EQMS.Domain.ViewModels.Security;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.QMS;

namespace EQMS.Service.Implementation.QMS
{
    public class DashBoardService : IDashBoardService
    {
        private EQMSDbContext _context;
        private readonly ICommonServices _commonService;
        public DashBoardService(EQMSDbContext _dbContext, ICommonServices commonService)
        {
            _context = _dbContext;
            _commonService = commonService;
        }
        #region withUser
        private (int, int) GetRaiseStats(int userId)
        {
            var submitted = _context.CUSTOMER_COMPLAINTs
                    .Where(e => e.IS_SUBMIT == "Y" && e.RAISE_BY == userId)
                    .Count();

            var draft = _context.CUSTOMER_COMPLAINTs
                    .Where(e => e.IS_SUBMIT == "N" && e.RAISE_BY == userId)
                    .Count();

            return (draft, submitted);
        }

        private (int, int, int) GetAssessmentStats(int userId)
        {
            var query = @"SELECT COUNT(DISTINCT COMPLAINT_NO)
        FROM (      --from complaint raise, matched with send_to who can edit data
              SELECT A.COMPLAINT_NO
                    
                FROM CUSTOMER_COMPLAINT A,
                     COMPLAINT_REVIEW_ASSESMENT F
               WHERE A.COMPLAINT_NO = F.COMPLAINT_NO(+)
                     AND A.IS_SUBMIT = 'Y'
                     AND A.IS_CANCELED != 'Y'
                     AND NVL (F.IS_SUBMIT, 'N') = 'N'
                     AND (A.SEND_TO = :param1)
                     AND A.COMPLAINT_NO NOT IN (SELECT COMPLAINT_NO
                                                  FROM COMPLAINT_REVIEW)
              
              UNION ALL
              --FROM REVIEW OF INITIAL ASSESSMENT
              SELECT
                     A.COMPLAINT_NO
                    
                FROM CUSTOMER_COMPLAINT A,
                     COMPLAINT_REVIEW_ASSESMENT F,
                     COMPLAINT_REVIEW G
               WHERE     A.COMPLAINT_NO = F.COMPLAINT_NO(+)
                     AND G.STATUS = 'Further Information Reuquired'
                     AND A.IS_SUBMIT = 'Y'
                     AND A.IS_CANCELED != 'Y'
                     AND A.COMPLAINT_NO = G.COMPLAINT_NO(+)
                     AND NVL (F.IS_SUBMIT, 'N') = 'N'
                     AND (A.SEND_TO = :param1))";

            var pending = _commonService.GetMaximumNumber<int>(query,
                _commonService.AddParameter(new string[] { userId.ToString(), userId.ToString() }));
            //_context.CUSTOMER_COMPLAINTs
            //    .Where(e => e.IS_SUBMIT == "Y"
            //        &&
            //             (e.SEND_TO == userId
            //            || _context.CC_GROUPs.Any(group => group.COMPLAINT_NO == e.COMPLAINT_NO
            //                && _context.EMAIL_GROUP_DTLs.Any(detail => detail.MST_ID == group.GROUP_ID
            //                    && detail.USER_ID == userId)))
            //        && !_context.COMPLAINT_REVIEW_ASSESMENTs.Any(x => x.COMPLAINT_NO == e.COMPLAINT_NO))
            //    .Count();

            var submitted = _context.COMPLAINT_REVIEW_ASSESMENTs
                    .Where(e => e.IS_SUBMIT == "Y" && e.ASSESMENT_BY == userId)
                    .Count();

            var draft = _context.COMPLAINT_REVIEW_ASSESMENTs
                    .Where(e => e.IS_SUBMIT == "N" && e.ASSESMENT_BY == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetInitialReviewStats(int userId)
        {
            var pending = _context.COMPLAINT_REVIEW_ASSESMENTs
                .Where(e => e.IS_SUBMIT == "Y"
                    && e.REVIEWED_BY == userId
                    && !_context.COMPLAINT_REVIEWs.Any(x => x.COMPLAINT_NO == e.COMPLAINT_NO))
                .Count();

            var submitted = _context.COMPLAINT_REVIEWs
                    .Where(e => e.IS_SUBMIT == "Y" && e.REVIEWED_BY == userId)
                    .Count();

            var draft = _context.COMPLAINT_REVIEWs
                    .Where(e => e.IS_SUBMIT == "N" && e.REVIEWED_BY == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetInvestigationStats(int userId)
        {
            var query = @"SELECT SUM (I) + SUM (R) + SUM (F) + SUM (Q) NUM
              FROM (SELECT COUNT (*) I,
                           0 R,
                           0 F,
                           0 Q
                      FROM COMPLAINT_REVIEW A,
                           COMPLAINT_INVESTIGATOR B,
                           CUSTOMER_COMPLAINT C
                     WHERE     A.IS_SUBMIT = 'Y'
                           AND A.COMPLAINT_NO = B.COMPLAINT_NO
                           AND A.COMPLAINT_NO = C.COMPLAINT_NO
                           AND A.STATUS != 'Close with Comments'
                           AND B.USER_ID = :param1
                           AND A.COMPLAINT_NO NOT IN (SELECT COMPLAINT_NO
                                                        FROM COMPLAINT_INVESTIGATION)
                   
                    UNION
                    SELECT 0 I,
                           0 R,
                           COUNT (*) F,
                           0 Q
                      FROM FUNCTIONAL_APPROVAL A, COMPLAINT_INVESTIGATOR B
                     WHERE     A.IS_SUBMIT = 'Y'
                           AND A.STATUS = 'Further Investigation'
                           AND A.COMPLAINT_NO = B.COMPLAINT_NO
                           AND B.USER_ID = :param1
                           AND A.COMPLAINT_NO NOT IN (SELECT NVL (COMPLAINT_NO, 0)
                                                        FROM COMPLAINT_INVESTIGATION
                                                       WHERE IS_SUBMIT = 'Y')
                    UNION
                    SELECT 0 I,
                           0 R,
                           0 F,
                           COUNT (*) Q
                      FROM QUALITY_APROVAL A, COMPLAINT_INVESTIGATOR B
                     WHERE     A.IS_SUBMIT = 'Y'
                           AND A.STATUS = 'Further Investigation'
                           AND A.COMPLAINT_NO = B.COMPLAINT_NO
                           AND B.USER_ID = :param1
                           AND A.COMPLAINT_NO NOT IN (SELECT NVL (COMPLAINT_NO, 0)
                                                        FROM COMPLAINT_INVESTIGATION
                                                       WHERE IS_SUBMIT = 'Y'))";

            var pending = _commonService.GetMaximumNumber<int>(query, _commonService.AddParameter(new string[] { userId.ToString() }));

            var submitted = _context.COMPLAINT_INVESTIGATIONs
                    .Where(e => e.IS_SUBMIT == "Y" && e.INVESTIGATED_BY == userId)
                    .Count();

            var draft = _context.COMPLAINT_INVESTIGATIONs
                    .Where(e => e.IS_SUBMIT == "N" && e.INVESTIGATED_BY == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetFunctionalStats(int userId)
        {
            var query = @"SELECT COUNT (*)
                  FROM CUSTOMER_COMPLAINT A,
                     PRODUCT_INFO B,
                     NATURE_OF_COMPLAINT_INFO C,
                     MANUFACTURING_SITE_INFO D,
                     FUNCTIONAL_APPROVER E,
                     COMPLAINT_INVESTIGATION H
               WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                     AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                     AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                     AND A.COMPLAINT_NO = E.COMPLAINT_NO
                     AND E.COMPLAINT_NO = H.COMPLAINT_NO
                     AND H.COMPLAINT_NO = A.COMPLAINT_NO
                     AND A.COMPLAINT_NO NOT IN
                            (SELECT COMPLAINT_NO
                               FROM QUALITY_APROVAL Q
                              WHERE     A.COMPLAINT_NO = Q.COMPLAINT_NO
                                    AND Q.STATUS = 'Approved')
                     AND H.IS_SUBMIT = 'Y'
                     AND E.USER_ID = :param1
                     AND (A.COMPLAINT_NO, E.USER_ID) NOT IN
                            (SELECT COMPLAINT_NO, REVIEWED_BY
                               FROM FUNCTIONAL_APPROVAL
                              WHERE IS_SUBMIT = 'Y')";

            var pending = _commonService.GetMaximumNumber<int>(query, _commonService.AddParameter(new string[] { userId.ToString() }));

            var submitted = _context.FUNCTIONAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y" && e.REVIEWED_BY == userId)
                    .Count();

            var draftQry = @"SELECT COUNT (*)
                FROM CUSTOMER_COMPLAINT A,
                     PRODUCT_INFO B,
                     NATURE_OF_COMPLAINT_INFO C,
                     MANUFACTURING_SITE_INFO D,
                     FUNCTIONAL_APPROVAL E,
                     FUNCTIONAL_APPROVER F
               WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                     AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                     AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                     AND A.COMPLAINT_NO = E.COMPLAINT_NO
                     AND E.COMPLAINT_NO = F.COMPLAINT_NO
                     AND E.REVIEWED_BY = F.USER_ID
                     AND E.REVIEWED_BY = :param1
                     AND E.IS_SUBMIT = 'N'
            ORDER BY A.COMPLAINT_NO";

            var draft = _commonService.GetMaximumNumber<int>(draftQry, _commonService.AddParameter(new string[] { userId.ToString() }));

            return (pending, submitted, draft);
        }

        private (int, int, int) GetQualityStats(int userId)
        {
            var query = @"SELECT COUNT (DISTINCT A.COMPLAINT_NO) PENDING
                  FROM CUSTOMER_COMPLAINT A,
                       QUALITY_APPROVER E,
                       COMPLAINT_REVIEW_ASSESMENT F,
                       FUNCTIONAL_APPROVAL G
                 WHERE     A.COMPLAINT_NO = E.COMPLAINT_NO
                       AND F.COMPLAINT_NO = A.COMPLAINT_NO
                       AND G.IS_SUBMIT = 'Y'
                       AND G.COMPLAINT_NO = E.COMPLAINT_NO

                       AND (SELECT COUNT (*)
                                    FROM FUNCTIONAL_APPROVER
                                    WHERE COMPLAINT_NO = G.COMPLAINT_NO) =
                                    (SELECT COUNT (*)
                                        FROM FUNCTIONAL_APPROVAL
                                    WHERE COMPLAINT_NO = G.COMPLAINT_NO AND STATUS = 'Approved')

                       AND E.USER_ID = :param1
                       AND E.COMPLAINT_NO NOT IN (SELECT COMPLAINT_NO
                                                    FROM QUALITY_APROVAL
                                                   WHERE     STATUS = 'Approved'
                                                         AND IS_SUBMIT = 'Y')";

            var pending = _commonService.GetMaximumNumber<int>(query, _commonService.AddParameter(new string[] { userId.ToString() }));

            var submitted = _context.QUALITY_APROVALs
                    .Where(e => e.IS_SUBMIT == "Y" && e.REVIEWED_BY == userId)
                    .Count();

            var draft = _context.QUALITY_APROVALs
                    .Where(e => e.IS_SUBMIT == "N" && e.REVIEWED_BY == userId)
                    .Count();

            return (pending, submitted, draft);
        }

        public ComplaintStatsVM GetStatistics(List<PermittedMenu> menus, int userId)
        {
            var model = new ComplaintStatsVM();

            if (menus.Any(e => e.MENU_ID == 24))
                (model.ComplaintRaiseDraft, model.ComplaintRaiseSubmitted) = GetRaiseStats(userId);
            if (menus.Any(e => e.MENU_ID == 26))
                (model.AssessmentPending, model.AssessmentSubmitted, model.AssessmentDraft) = GetAssessmentStats(userId);
            if (menus.Any(e => e.MENU_ID == 33))
                (model.InitReviewPending, model.InitReviewSubmitted, model.InitReviewDraft) = GetInitialReviewStats(userId);
            if (menus.Any(e => e.MENU_ID == 28))
                (model.InvestigationPending, model.InvestigationSubmitted, model.InvestigationDraft) = GetInvestigationStats(userId);
            if (menus.Any(e => e.MENU_ID == 30))
                (model.FunctionalPending, model.FunctionalSubmitted, model.FunctionalDraft) = GetFunctionalStats(userId);
            if (menus.Any(e => e.MENU_ID == 31))
                (model.QualityPending, model.QualitySubmitted, model.QualityDraft) = GetQualityStats(userId);

            return model;
        }
        #endregion

        #region withoutUser
        private (int, int) GetRaiseStats()
        {
            var submitted = _context.CUSTOMER_COMPLAINTs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.CUSTOMER_COMPLAINTs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (draft, submitted);
        }

        private (int, int, int) GetAssessmentStats()
        {
            var pending = _context.CUSTOMER_COMPLAINTs
                .Where(e => e.IS_SUBMIT == "Y"
                    && !_context.COMPLAINT_REVIEW_ASSESMENTs.Any(x => x.COMPLAINT_NO == e.COMPLAINT_NO))
                .Count();

            var submitted = _context.COMPLAINT_REVIEW_ASSESMENTs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.COMPLAINT_REVIEW_ASSESMENTs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetInitialReviewStats()
        {
            var pending = _context.COMPLAINT_REVIEW_ASSESMENTs
                .Where(e => e.IS_SUBMIT == "Y"
                    && !_context.COMPLAINT_REVIEWs.Any(x => x.COMPLAINT_NO == e.COMPLAINT_NO))
                .Count();

            var submitted = _context.COMPLAINT_REVIEWs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.COMPLAINT_REVIEWs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetInvestigationStats()
        {
            var query = @"SELECT SUM (I) + SUM (R) + SUM (F) + SUM (Q) NUM
              FROM (SELECT COUNT (*) I,
                           0 R,
                           0 F,
                           0 Q
                      FROM COMPLAINT_REVIEW A,
                           COMPLAINT_INVESTIGATOR B,
                           CUSTOMER_COMPLAINT C
                     WHERE     A.IS_SUBMIT = 'Y'
                           AND A.COMPLAINT_NO = B.COMPLAINT_NO
                           AND A.COMPLAINT_NO = C.COMPLAINT_NO
                           AND A.STATUS != 'Close with Comments'
                           AND A.COMPLAINT_NO NOT IN (SELECT COMPLAINT_NO
                                                        FROM COMPLAINT_INVESTIGATION)
                   
                    UNION
                    SELECT 0 I,
                           0 R,
                           COUNT (*) F,
                           0 Q
                      FROM FUNCTIONAL_APPROVAL A, COMPLAINT_INVESTIGATOR B
                     WHERE     A.IS_SUBMIT = 'Y'
                           AND A.STATUS = 'Further Investigation'
                           AND A.COMPLAINT_NO = B.COMPLAINT_NO
                           AND A.COMPLAINT_NO NOT IN (SELECT NVL (COMPLAINT_NO, 0)
                                                        FROM COMPLAINT_INVESTIGATION
                                                       WHERE IS_SUBMIT = 'Y')
                    UNION
                    SELECT 0 I,
                           0 R,
                           0 F,
                           COUNT (*) Q
                      FROM QUALITY_APROVAL A, COMPLAINT_INVESTIGATOR B
                     WHERE     A.IS_SUBMIT = 'Y'
                           AND A.STATUS = 'Further Investigation'
                           AND A.COMPLAINT_NO = B.COMPLAINT_NO
                           AND A.COMPLAINT_NO NOT IN (SELECT NVL (COMPLAINT_NO, 0)
                                                        FROM COMPLAINT_INVESTIGATION
                                                       WHERE IS_SUBMIT = 'Y'))";

            var pending = _commonService.GetMaximumNumber<int>(query, _commonService.AddParameter(new string[] { }));

            var submitted = _context.COMPLAINT_INVESTIGATIONs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.COMPLAINT_INVESTIGATIONs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetFunctionalStats()
        {
            var query = @"SELECT COUNT (*)
                  FROM CUSTOMER_COMPLAINT A,
                     PRODUCT_INFO B,
                     NATURE_OF_COMPLAINT_INFO C,
                     MANUFACTURING_SITE_INFO D,
                     FUNCTIONAL_APPROVER E,
                     COMPLAINT_INVESTIGATION H
               WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                     AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                     AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                     AND A.COMPLAINT_NO = E.COMPLAINT_NO
                     AND E.COMPLAINT_NO = H.COMPLAINT_NO
                     AND H.COMPLAINT_NO = A.COMPLAINT_NO
                     AND A.COMPLAINT_NO NOT IN
                            (SELECT COMPLAINT_NO
                               FROM QUALITY_APROVAL Q
                              WHERE     A.COMPLAINT_NO = Q.COMPLAINT_NO
                                    AND Q.STATUS = 'Approved')
                     AND H.IS_SUBMIT = 'Y'
                     AND (A.COMPLAINT_NO, E.USER_ID) NOT IN
                            (SELECT COMPLAINT_NO, REVIEWED_BY
                               FROM FUNCTIONAL_APPROVAL
                              WHERE IS_SUBMIT = 'Y')";

            var pending = _commonService.GetMaximumNumber<int>(query, _commonService.AddParameter(new string[] { }));

            var submitted = _context.FUNCTIONAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.FUNCTIONAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }

        private (int, int, int) GetQualityStats()
        {
            var query = @"SELECT COUNT (DISTINCT A.COMPLAINT_NO) PENDING
                  FROM CUSTOMER_COMPLAINT A,
                       QUALITY_APPROVER E,
                       COMPLAINT_REVIEW_ASSESMENT F,
                       FUNCTIONAL_APPROVAL G
                 WHERE     A.COMPLAINT_NO = E.COMPLAINT_NO
                       AND F.COMPLAINT_NO = A.COMPLAINT_NO
                       AND G.IS_SUBMIT = 'Y'
                       AND G.COMPLAINT_NO = E.COMPLAINT_NO

                       AND (SELECT COUNT (*)
                                    FROM FUNCTIONAL_APPROVER
                                    WHERE COMPLAINT_NO = G.COMPLAINT_NO) =
                                    (SELECT COUNT (*)
                                        FROM FUNCTIONAL_APPROVAL
                                    WHERE COMPLAINT_NO = G.COMPLAINT_NO AND STATUS = 'Approved')

                       AND E.COMPLAINT_NO NOT IN (SELECT COMPLAINT_NO
                                                    FROM QUALITY_APROVAL
                                                   WHERE     STATUS = 'Approved'
                                                         AND IS_SUBMIT = 'Y')";

            var pending = _commonService.GetMaximumNumber<int>(query, _commonService.AddParameter(new string[] { }));

            var submitted = _context.QUALITY_APROVALs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            var draft = _context.QUALITY_APROVALs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return (pending, submitted, draft);
        }


        //public ComplaintStatsVM GetStatistics(List<PermittedMenu> menus)
        //{
        //    var model = new ComplaintStatsVM();

        //    if (menus.Any(e => e.MENU_ID == 24))
        //        (model.ComplaintRaiseDraft, model.ComplaintRaiseSubmitted) = GetRaiseStats();
        //    if (menus.Any(e => e.MENU_ID == 26))
        //        (model.AssessmentPending, model.AssessmentSubmitted, model.AssessmentDraft) = GetAssessmentStats();
        //    if (menus.Any(e => e.MENU_ID == 33))
        //        (model.InitReviewPending, model.InitReviewSubmitted, model.InitReviewDraft) = GetInitialReviewStats();
        //    if (menus.Any(e => e.MENU_ID == 28))
        //        (model.InvestigationPending, model.InvestigationSubmitted, model.InvestigationDraft) = GetInvestigationStats();
        //    if (menus.Any(e => e.MENU_ID == 30))
        //        (model.FunctionalPending, model.FunctionalSubmitted, model.FunctionalDraft) = GetFunctionalStats();
        //    if (menus.Any(e => e.MENU_ID == 31))
        //        (model.QualityPending, model.QualitySubmitted, model.QualityDraft) = GetQualityStats();

        //    return model;
        //}
        #endregion

        public List<DashboardStatsVM> GetComplaintStats(string siteCode)
        {
            //var model = GetStatistics(menus);

            var data = new List<DashboardStatsVM>();

            // Raise
            //if (menus.Any(e => e.MENU_ID == 24))
            data.Add(new DashboardStatsVM
            {
                Title = "Total Raised",
                Submitted = _context.CUSTOMER_COMPLAINTs
                    .Where(e => e.IS_SUBMIT == "Y"
                        && (e.MANUFACTURING_SITE_CODE == siteCode || "All" == siteCode))
                    .Count()
            });

            // Add Assessment stats
            //if (menus.Any(e => e.MENU_ID == 26))
            data.Add(new DashboardStatsVM
            {
                Title = "Initial Assessment (Submitted)",
                Submitted = _context.COMPLAINT_REVIEW_ASSESMENTs
                    .Where(e => e.IS_SUBMIT == "Y"
                        && (e.COMPLAINT_NONavigation.MANUFACTURING_SITE_CODE == siteCode || "All" == siteCode))
                    .Count()
            });

            // Add Initial Review stats
            //if (menus.Any(e => e.MENU_ID == 33))
            //data.Add(new DashboardStatsVM
            //{
            //    Title = "Review of Initial Assessment (Submitted)",
            //    Submitted = _context.COMPLAINT_REVIEWs
            //        .Where(e => e.IS_SUBMIT == "Y")
            //        .Count()
            //});

            // Add Investigation stats
            //if (menus.Any(e => e.MENU_ID == 28))
            data.Add(new DashboardStatsVM
            {
                Title = "Investigation (Submitted)",
                Submitted = _context.COMPLAINT_INVESTIGATIONs
                    .Where(e => e.IS_SUBMIT == "Y"
                        && (e.COMPLAINT_NONavigation.MANUFACTURING_SITE_CODE == siteCode || "All" == siteCode))
                    .Count()
            });

            // Add Functional stats
            //if (menus.Any(e => e.MENU_ID == 30))
            var query = @"SELECT COUNT(DISTINCT A.COMPLAINT_NO)
                FROM 
                     COMPLAINT_INVESTIGATION A,
                     FUNCTIONAL_APPROVAL B,
                     CUSTOMER_COMPLAINT C
               WHERE A.COMPLAINT_NO = B.COMPLAINT_NO
                     AND A.IS_SUBMIT = 'Y'
                     AND B.IS_SUBMIT = 'Y'
                     AND A.COMPLAINT_NO = C.COMPLAINT_NO
                     AND B.STATUS = 'Approved'
                     AND (C.MANUFACTURING_SITE_CODE = :param1 OR :param2 = 'All')
                     AND (SELECT COUNT (*)
                            FROM FUNCTIONAL_APPROVER
                           WHERE COMPLAINT_NO = A.COMPLAINT_NO AND REVIEWER_TYPE = 'Lead') =
                            (SELECT COUNT (*)
                               FROM FUNCTIONAL_APPROVAL
                              WHERE     COMPLAINT_NO = A.COMPLAINT_NO
                                    AND STATUS = 'Approved'
                                    AND IS_SUBMIT = 'Y')";

            data.Add(new DashboardStatsVM
            {
                Title = "Functional Approval (Submitted)",
                Submitted = _commonService.GetMaximumNumber<int>(query, _commonService.AddParameter(new string[] { siteCode, siteCode }))
            });

            // Add Quality stats
            //if (menus.Any(e => e.MENU_ID == 31))
            data.Add(new DashboardStatsVM
            {
                Title = "Quality Approval (Submitted)",
                Submitted = _context.QUALITY_APROVALs
                    .Where(e => e.IS_SUBMIT == "Y"
                        && (e.COMPLAINT_NONavigation.MANUFACTURING_SITE_CODE == siteCode || "All" == siteCode))
                    .Count()
            });

            //if (menus.Any(e => e.MENU_ID == 31))
            data.Add(new DashboardStatsVM
            {
                Title = "CAPA Closed",
                Submitted = _context.CAPA_STATUS_REVIEWs
                    .Where(e => e.IS_SUBMIT == "Y"
                        && (e.COMPLAINT_NONavigation.MANUFACTURING_SITE_CODE == siteCode || "All" == siteCode))
                    .Count()
            });

            return data;
        }
    }
}
