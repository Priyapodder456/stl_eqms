using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.QMS
{
    public interface IInvestigationService : IBaseService<COMPLAINT_INVESTIGATION>
    {
        Task<string> GetComplaintList(string userId);

        Task Add(COMPLAINT_INVESTIGATION model);

        Task Update(COMPLAINT_INVESTIGATION model);

        Task<string> GetInvestigationList(ReportParams model);

        Task<string> GetInvestigationDetails(string complaintNo);

        Task<string> GetInvestigation(string complaintNo);

        Task<string> GetFunctionalApprover(string id);
        Task<string> GetQualityApprover(string id);

        Task<string> GetCapa(string id);

        Task<string> GetComplaintDetails(string compaintNo);
    }
}