using EQMS.Domain.Entities;
using EQMS.Domain.Common;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IChangePlanService : IBaseService<CC_CHANGE_PLAN>
    {
        Task<string> GetCCNumbers(string userId);
        Task<string> GetFuncApprover(string ccRaiseNo);
        Task<string> GetActionSummery(string ccRaiseNo);
        Task<string> GetFilteredList(ReportParams model);
        Task Add(CC_CHANGE_PLAN model);
        Task Update(CC_CHANGE_PLAN model);
    }
}