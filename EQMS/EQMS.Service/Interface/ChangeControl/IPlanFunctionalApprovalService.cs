using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IPlanFunctionalApprovalService : IBaseService<CC_CHANGE_PLAN_FUNC_APPROVAL>
    {
        Task<string> GetPlanList(string userId);
        Task<string> GetChangePlan(string raiseCCNo);
        Task<string> GetChangePlanSummaries(string raiseCCNo);
        Task<string> FilterFuncApprovalList(ReportParams model);
        Task Add(CC_CHANGE_PLAN_FUNC_APPROVAL model);
        Task Update(CC_CHANGE_PLAN_FUNC_APPROVAL model);
    }
}