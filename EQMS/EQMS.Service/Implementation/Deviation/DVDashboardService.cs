using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels;
using EQMS.Domain.ViewModels.Security;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.Deviation;

namespace EQMS.Service.Implementation.Deviation
{
    public class DVDashboardService : IDVDashboardService
    {
        private EQMSDbContext _context;
        private readonly ICommonServices _commonService;

        public DVDashboardService(EQMSDbContext _dbContext, ICommonServices commonService)
        {
            _context = _dbContext;
            _commonService = commonService;
        }
        #region With User
        public DashboardStatsVM GetDeviationRaiseStats(int userId)
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/RaiseDeviation/Index",
                Title = "Raise Deviation",
            };

            model.Submitted = _context.DV_RAISEs
                 .Where(e => e.IS_SUBMIT == "Y" && e.RAISE_BY == userId)
                 .Count();

            model.Draft = _context.DV_RAISEs
                    .Where(e => e.IS_SUBMIT == "N" && e.RAISE_BY == userId)
                    .Count();

            return model;
        }

        public async Task<DashboardStatsVM> GetInitialAssessmentStats(int userId)
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/InitialAssessment/Index",
                Title = "Initial Assessment",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                        FROM DV_RAISE
                        WHERE IS_SUBMIT = 'Y'
                        AND ASSIGNED_TO = :UserId
                        AND DEVIATION_NO NOT IN (
                            SELECT DEVIATION_NO
                            FROM DV_INITIAL_ASSESSMENT
                            WHERE IS_SUBMIT = 'Y')";

            var parameters = new Dictionary<string, string> { { ":UserId", userId.ToString() } };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);

            model.Submitted = _context.DV_INITIAL_ASSESSMENTs
                    .Where(e => e.IS_SUBMIT == "Y" && e.ASSESS_BY == userId)
                    .Count();

            model.Draft = _context.DV_INITIAL_ASSESSMENTs
                    .Where(e => e.IS_SUBMIT == "N" && e.ASSESS_BY == userId)
                    .Count();

            model.Pending = p - model.Draft;

            return model;
        }

        public async Task<DashboardStatsVM> GetInvestigationCapa(int userId)
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/InvestigationCapa/Index",
                Title = "Investigation & CAPA",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                            FROM DV_RAISE A, DV_INITIAL_ASSESSMENT B, DV_INVESTIGATION_TEAM C
                             WHERE A.DEVIATION_NO = B.DEVIATION_NO
                             AND B.DEVIATION_NO = C.DEVIATION_NO
                             AND B.IS_SUBMIT = 'Y'
                             AND C.USER_ID = :userId
                             AND A.DEVIATION_NO NOT IN (SELECT C.DEVIATION_NO
                                                          FROM DV_INVESTIGATION C
                                                         WHERE C.IS_SUBMIT = 'Y')";
            var parameters = new Dictionary<string, string> { { ":UserId", userId.ToString() } };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);

            model.Submitted = _context.DV_INVESTIGATIONs
                    .Where(e => e.IS_SUBMIT == "Y" && e.INVESTIGATE_BY == userId)
                    .Count();

            model.Draft = _context.DV_INVESTIGATIONs
                    .Where(e => e.IS_SUBMIT == "N" && e.INVESTIGATE_BY == userId)
                    .Count();

            model.Pending = p - model.Draft;

            return model;
        }

        public async Task<DashboardStatsVM> GetICapaFunctionalApprovalStats(int userId)
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/CapaFunctionalApproval/Index",
                Title = "CAPA Functional Approval",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                                        FROM DV_INVESTIGATION A
                                        JOIN DV_FUNCTIONAL_APPROVER B ON A.DEVIATION_NO = B.DEVIATION_NO
                                        JOIN USER_INFO UI ON B.APPROVER_ID = UI.USER_ID
                                        JOIN DV_RAISE C ON A.DEVIATION_NO = C.DEVIATION_NO
                                    WHERE
                                        A.IS_SUBMIT = 'Y'
                                        AND B.APPROVER_ID = :UserId
                                        AND B.DEVIATION_NO NOT IN (
                                            SELECT C.DEVIATION_NO
                                            FROM DV_FUNCTIONAL_APPROVAL C
                                            WHERE C.IS_SUBMIT = 'Y'
                                            AND C.APPROVED_BY = :UserId)";
            var parameters = new Dictionary<string, string> { { ":UserId", userId.ToString() } };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);

            model.Submitted = _context.DV_FUNCTIONAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y" && e.APPROVED_BY == userId)
                    .Count();

            model.Draft = _context.DV_FUNCTIONAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N" && e.APPROVED_BY == userId)
                    .Count();

            model.Pending = p - model.Draft;
            return model;
        }

        public async Task<DashboardStatsVM> GetICapaQualityApprovalStats(int userId)
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/CapaQualityApproval/Index",
                Title = "CAPA Quality Approval",
            };

            var pendingNDraftQuery = @"SELECT COUNT(*)
                                       FROM DV_INVESTIGATION A, DV_RAISE B
                                        WHERE A.DEVIATION_NO = B.DEVIATION_NO
                                        AND (SELECT COUNT (*)
                                            FROM DV_FUNCTIONAL_APPROVER
                                            WHERE DEVIATION_NO = A.DEVIATION_NO) =
                                            (SELECT COUNT (*)
                                                FROM DV_FUNCTIONAL_APPROVAL
                                                WHERE     DEVIATION_NO = A.DEVIATION_NO
                                                    AND STATUS = 'Approved'
                                                    AND IS_SUBMIT = 'Y')

                                             AND A.IS_SUBMIT = 'Y'
                                             AND A.QUALITY_APPROVER_ID = :param1
                                             AND A.DEVIATION_NO NOT IN
                                                    (SELECT DEVIATION_NO
                                                       FROM DV_QUALITY_APPROVAL QA
                                                      WHERE QA.IS_SUBMIT = 'Y')";

            var parameters = new Dictionary<string, string> { { ":UserId", userId.ToString() } };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);
            model.Submitted = _context.DV_QUALITY_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y" && e.APPROVED_BY == userId)
                    .Count();

            model.Draft = _context.DV_QUALITY_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N" && e.APPROVED_BY == userId)
                    .Count();

            model.Pending = p - model.Draft;
            return model;
        }

        public async Task<DashboardStatsVM> GetICapaExecutionStats(int userId)
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/CapaExecution/Index",
                Title = "CAPA Execution",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                FROM DV_RAISE A, DV_INVESTIGATION B, DV_QUALITY_APPROVAL C
               WHERE     A.DEVIATION_NO = B.DEVIATION_NO
                     AND A.DEVIATION_NO = C.DEVIATION_NO
                     AND C.IS_SUBMIT = 'Y'
                     AND C.STATUS = 'Approved'
                     AND B.INVESTIGATE_BY = :param1
                     AND A.DEVIATION_NO NOT IN (SELECT D.DEVIATION_NO
                                                  FROM DV_CAPA_EXECUTION D
                                                 WHERE D.IS_SUBMIT = 'Y')";

            var parameters = new Dictionary<string, string> { { ":userId", userId.ToString() } };
            model.Pending = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);
            //var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery);

            model.Submitted = _context.DV_CAPA_EXECUTIONs
                    .Where(e => e.IS_SUBMIT == "Y" && e.UPDATED_BY == userId)
                    .Count();

            model.Draft = _context.DV_CAPA_EXECUTIONs
                    .Where(e => e.IS_SUBMIT == "N" && e.UPDATED_BY == userId)
                    .Count();

            //model.Pending = p - model.Draft;
            return model;
        }

        public async Task<DashboardStatsVM> GetIQaFinalApprovalStats(int userId)
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/QAFinalApproval/Index",
                Title = "QA Final Review",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                                         FROM DV_RAISE A, DV_CAPA_EXECUTION B
                                         WHERE A.DEVIATION_NO = B.DEVIATION_NO
                                         AND B.IS_SUBMIT = 'Y'
                                         AND B.FINAL_REVIWER_ID = :param1
                                         AND A.DEVIATION_NO NOT IN (SELECT C.DEVIATION_NO
                                                                      FROM DV_QA_FINAL_REVIEW C
                                                                     WHERE C.IS_SUBMIT = 'Y')";
            var parameters = new Dictionary<string, string> { { ":userId", userId.ToString() } };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);

            model.Submitted = _context.DV_QA_FINAL_REVIEWs
                    .Where(e => e.IS_SUBMIT == "Y" && e.APPROVED_BY == userId)
                    .Count();

            model.Draft = _context.DV_QA_FINAL_REVIEWs
                    .Where(e => e.IS_SUBMIT == "N" && e.APPROVED_BY == userId)
                    .Count();

            model.Pending = p - model.Draft;
            return model;
        }

        #endregion

        #region without User

        public DashboardStatsVM GetDeviationRaiseStats()
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/RaiseDeviation/Index",
                Title = "Raise Deviation",
            };

            model.Submitted = _context.DV_RAISEs
                 .Where(e => e.IS_SUBMIT == "Y")
                 .Count();

            model.Draft = _context.DV_RAISEs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            return model;
        }

        public async Task<DashboardStatsVM> GetInitialAssessmentStats()
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/InitialAssessment/Index",
                Title = "Initial Assessment",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                        FROM DV_RAISE
                        WHERE IS_SUBMIT = 'Y'
                        AND DEVIATION_NO NOT IN (
                            SELECT DEVIATION_NO
                            FROM DV_INITIAL_ASSESSMENT
                            WHERE IS_SUBMIT = 'Y')";

            var parameters = new Dictionary<string, string> { };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);

            model.Submitted = _context.DV_INITIAL_ASSESSMENTs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            model.Draft = _context.DV_INITIAL_ASSESSMENTs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            model.Pending = p - model.Draft;

            return model;
        }

        public async Task<DashboardStatsVM> GetInvestigationCapa()
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/InvestigationCapa/Index",
                Title = "Investigation & CAPA",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                            FROM DV_RAISE A, DV_INITIAL_ASSESSMENT B
                             WHERE A.DEVIATION_NO = B.DEVIATION_NO
                             AND B.IS_SUBMIT = 'Y'
                             AND A.DEVIATION_NO NOT IN (SELECT C.DEVIATION_NO
                                                          FROM DV_INVESTIGATION C
                                                         WHERE C.IS_SUBMIT = 'Y')";
            var parameters = new Dictionary<string, string> { };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);

            model.Submitted = _context.DV_INVESTIGATIONs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            model.Draft = _context.DV_INVESTIGATIONs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            model.Pending = p - model.Draft;

            return model;
        }

        public async Task<DashboardStatsVM> GetICapaFunctionalApprovalStats()
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/CapaFunctionalApproval/Index",
                Title = "CAPA Functional Approval",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                                        FROM DV_INVESTIGATION A
                                    WHERE
                                        A.IS_SUBMIT = 'Y'
                                        AND A.DEVIATION_NO NOT IN (
                                            SELECT DEVIATION_NO
                                            FROM DV_FUNCTIONAL_APPROVAL
                                            WHERE IS_SUBMIT = 'Y')";

            var parameters = new Dictionary<string, string> { };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);

            model.Submitted = _context.DV_FUNCTIONAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            model.Draft = _context.DV_FUNCTIONAL_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            model.Pending = p - model.Draft;
            return model;
        }

        public async Task<DashboardStatsVM> GetICapaQualityApprovalStats()
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/CapaQualityApproval/Index",
                Title = "CAPA Quality Approval",
            };

            var pendingNDraftQuery = @"SELECT COUNT(*)
                                       FROM DV_INVESTIGATION A, DV_RAISE B
                                        WHERE A.DEVIATION_NO = B.DEVIATION_NO
                                        AND (SELECT COUNT (*)
                                            FROM DV_FUNCTIONAL_APPROVER
                                            WHERE DEVIATION_NO = A.DEVIATION_NO) =
                                            (SELECT COUNT (*)
                                                FROM DV_FUNCTIONAL_APPROVAL
                                                WHERE     DEVIATION_NO = A.DEVIATION_NO
                                                    AND STATUS = 'Approved'
                                                    AND IS_SUBMIT = 'Y')

                                             AND A.IS_SUBMIT = 'Y'
                                             AND A.DEVIATION_NO NOT IN
                                                    (SELECT DEVIATION_NO
                                                       FROM DV_QUALITY_APPROVAL QA
                                                      WHERE QA.IS_SUBMIT = 'Y')";

            var parameters = new Dictionary<string, string> { };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);
            model.Submitted = _context.DV_QUALITY_APPROVALs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            model.Draft = _context.DV_QUALITY_APPROVALs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            model.Pending = p - model.Draft;
            return model;
        }

        public async Task<DashboardStatsVM> GetICapaExecutionStats()
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/CapaExecution/Index",
                Title = "CAPA Execution",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                FROM DV_RAISE A, DV_INVESTIGATION B, DV_QUALITY_APPROVAL C
               WHERE     A.DEVIATION_NO = B.DEVIATION_NO
                     AND A.DEVIATION_NO = C.DEVIATION_NO
                     AND C.IS_SUBMIT = 'Y'
                     AND C.STATUS = 'Approved'
                     AND A.DEVIATION_NO NOT IN (SELECT D.DEVIATION_NO
                                                  FROM DV_CAPA_EXECUTION D
                                                 WHERE D.IS_SUBMIT = 'Y')";

            var parameters = new Dictionary<string, string> { };
            model.Pending = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);
            //var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery);

            model.Submitted = _context.DV_CAPA_EXECUTIONs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            model.Draft = _context.DV_CAPA_EXECUTIONs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            //model.Pending = p - model.Draft;
            return model;
        }

        public async Task<DashboardStatsVM> GetIQaFinalApprovalStats()
        {
            var model = new DashboardStatsVM
            {
                Link = "/Deviation/QAFinalApproval/Index",
                Title = "QA Final Review",
            };

            var pendingNDraftQuery = @"SELECT count(*)
                                         FROM DV_RAISE A, DV_CAPA_EXECUTION B
                                         WHERE A.DEVIATION_NO = B.DEVIATION_NO
                                         AND B.IS_SUBMIT = 'Y'
                                         AND A.DEVIATION_NO NOT IN (SELECT C.DEVIATION_NO
                                                                      FROM DV_QA_FINAL_REVIEW C
                                                                     WHERE C.IS_SUBMIT = 'Y')";

            var parameters = new Dictionary<string, string> { };
            var p = await _commonService.GetMaximumNumberAsyn<int>(pendingNDraftQuery, parameters);

            model.Submitted = _context.DV_QA_FINAL_REVIEWs
                    .Where(e => e.IS_SUBMIT == "Y")
                    .Count();

            model.Draft = _context.DV_QA_FINAL_REVIEWs
                    .Where(e => e.IS_SUBMIT == "N")
                    .Count();

            model.Pending = p - model.Draft;
            return model;
        }

        public async Task<List<DashboardStatsVM>> DeviationStats(List<PermittedMenu> menus)
        {
            var data = new List<DashboardStatsVM>();

            if (menus.Any(e => e.MENU_ID == 47))
                data.Add(GetDeviationRaiseStats());
            if (menus.Any(e => e.MENU_ID == 52))
                data.Add(await GetInitialAssessmentStats());
            if (menus.Any(e => e.MENU_ID == 55))
                data.Add(await GetInvestigationCapa());
            if (menus.Any(e => e.MENU_ID == 59))
                data.Add(await GetICapaFunctionalApprovalStats());
            if (menus.Any(e => e.MENU_ID == 65))
                data.Add(await GetICapaQualityApprovalStats());
            if (menus.Any(e => e.MENU_ID == 66))
                data.Add(await GetICapaExecutionStats());
            if (menus.Any(e => e.MENU_ID == 61))
                data.Add(await GetIQaFinalApprovalStats());

            return data;
        }
        #endregion

        public async Task<List<DashboardStatsVM>> DeviationStatsForHome(string siteCode)
        {
            var data = new List<DashboardStatsVM>();

            data.Add(new DashboardStatsVM
            {
                Title = "Total Raised",
                Submitted = _context.DV_RAISEs.Where(e => e.IS_SUBMIT == "Y"
                    && (e.MANUFACTURED_BY == siteCode || siteCode == "All")).Count()
            });

            data.Add(new DashboardStatsVM
            {
                Title = "Initial Assessment (Submitted)",
                Submitted = _context.DV_INITIAL_ASSESSMENTs.Where(e => e.IS_SUBMIT == "Y"
                    && (e.DEVIATION_NONavigation.MANUFACTURED_BY == siteCode || siteCode == "All")).Count()
            });

            data.Add(new DashboardStatsVM
            {
                Title = "Investigation & CAPA (Submitted)",
                Submitted = _context.DV_INVESTIGATIONs.Where(e => e.IS_SUBMIT == "Y"
                    && (e.DEVIATION_NONavigation.MANUFACTURED_BY == siteCode || siteCode == "All")).Count()
            });

            var query = @"SELECT Count(A.DEVIATION_NO)
                FROM DV_INVESTIGATION A, DV_RAISE B
                WHERE (SELECT COUNT (*)
                                        FROM DV_FUNCTIONAL_APPROVER
                                        WHERE DEVIATION_NO = A.DEVIATION_NO) =
                                        (SELECT COUNT (*)
                                            FROM DV_FUNCTIONAL_APPROVAL
                                            WHERE     DEVIATION_NO = A.DEVIATION_NO
                                                AND STATUS = 'Approved'
                                                AND IS_SUBMIT = 'Y')
                AND A.DEVIATION_NO = B.DEVIATION_NO
                AND B.MANUFACTURED_BY = :param1
                AND A.IS_SUBMIT = 'Y'";

            data.Add(new DashboardStatsVM
            {
                Title = "Functional Approval (Submitted)",
                Submitted = await _commonService.GetMaximumNumberAsyn<int>(query, 
                _commonService.AddParameter(new string[] { siteCode }))
            });

            data.Add(new DashboardStatsVM
            {
                Title = "Quality Approval (Submitted)",
                Submitted = _context.DV_QUALITY_APPROVALs.Where(e => e.IS_SUBMIT == "Y"
                    && (e.DEVIATION_NONavigation.MANUFACTURED_BY == siteCode || siteCode == "All")).Count()
            });

            data.Add(new DashboardStatsVM
            {
                Title = "Closed (Quality Final Review Completed)",
                Submitted = _context.DV_QA_FINAL_REVIEWs.Where(e => e.IS_SUBMIT == "Y"
                    && (e.DEVIATION_NONavigation.MANUFACTURED_BY == siteCode || siteCode == "All")).Count()
            });

            return data;
        }
    }
}