using EQMS.Domain.ViewModels;
using EQMS.Domain.ViewModels.Security;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface ICCDashBoardService
    {
        List<DashboardStatsVM> GetChangeControlStats(List<PermittedMenu> menus);
        ChangeControlStatsVM GetStatistics(List<PermittedMenu> menus, int userId);
        List<DashboardStatsVM> GetCCStatsForHome(string siteCode);
    }
}
