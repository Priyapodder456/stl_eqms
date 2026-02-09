using EQMS.Domain.ViewModels;
using EQMS.Domain.ViewModels.Security;

namespace EQMS.Service.Interface.QMS
{
    public interface IDashBoardService
    {
        ComplaintStatsVM GetStatistics(List<PermittedMenu> menus, int userId);
        List<DashboardStatsVM> GetComplaintStats(string siteCode);
    }
}
