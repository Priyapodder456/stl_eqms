using EQMS.Domain.Common;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IActionStatusService
    {
        Task<string> GetActionStatus(ReportParams model);
    }
}
