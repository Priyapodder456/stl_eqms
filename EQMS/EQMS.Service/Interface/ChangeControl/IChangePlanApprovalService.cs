using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IChangePlanApprovalService : IBaseService<CC_CHANGE_PLAN_APPROVAL>
    {
        Task<string> GetFuncApprovalList(string userId);
        Task<string> GetFunctionalApproval(string raiseCCNo);
        Task<string> FilterPlanApprovalList(ReportParams model);
        Task Add(CC_CHANGE_PLAN_APPROVAL model);
        Task Update(CC_CHANGE_PLAN_APPROVAL model);
    }
}