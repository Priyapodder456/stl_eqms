using EQMS.Domain.ViewModels;
using EQMS.Domain.ViewModels.Security;

namespace EQMS.Service.Interface.Deviation
{
    public interface IDVDashboardService
    {
        DashboardStatsVM GetDeviationRaiseStats(int userId);

        //Task<DeviationStatsVM> GetImmediateActionStats();
        Task<DashboardStatsVM> GetInitialAssessmentStats(int userId);

        Task<DashboardStatsVM> GetInvestigationCapa(int userId);

        Task<DashboardStatsVM> GetICapaFunctionalApprovalStats(int userId);

        Task<DashboardStatsVM> GetICapaQualityApprovalStats(int userId);

        Task<DashboardStatsVM> GetICapaExecutionStats(int userId);

        Task<DashboardStatsVM> GetIQaFinalApprovalStats(int userId);
        Task<List<DashboardStatsVM>> DeviationStats(List<PermittedMenu> menus);
        Task<List<DashboardStatsVM>> DeviationStatsForHome(string siteCode);
    }
}