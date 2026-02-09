using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.QMS
{
    public interface IFunctionalApprovalService : IBaseService<FUNCTIONAL_APPROVAL>
    {
        Task<string> GetComplaintsForApproval(string userId);

        Task<string> GetApprovalList(ReportParams model);

        Task Add(FUNCTIONAL_APPROVAL model);

        Task Update(FUNCTIONAL_APPROVAL model);

        Task<string> GetFunctionalApproval(string complaintNo);

        Task<string> GetLastFunctionalApproval(string complaintNo);
    }
}