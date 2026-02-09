using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IImplementationService : IBaseService<CC_IMPLEMENTATION>
    {
        Task<string> GetPlanApprovalList(string userId);
        Task<string> GetPlanApproval(string raiseCCNo);
        //Task<string> GetImplementationStatus(string ccRaiseNo);
        Task<string> GetImplementationStatusDetails(string raiseCCNo);
        Task<string> FilterImplementationList(ReportParams model);
        Task Add(CC_IMPLEMENTATION model);
        Task Update(CC_IMPLEMENTATION model);

    }
}