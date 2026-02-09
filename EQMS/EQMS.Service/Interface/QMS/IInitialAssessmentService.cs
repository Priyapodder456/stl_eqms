using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.QMS
{
    public interface IInitialAssessmentService : IBaseService<CUSTOMER_COMPLAINT>
    {
        Task<string> GetComplaintNo();

        Task<string> GetPendingComplaintList(string userId);
        Task<string> GetReviewData(string complaintNo);
        Task Add(CUSTOMER_COMPLAINT complaint);

        Task Update(CUSTOMER_COMPLAINT complaint);

        Task DeleteAttachment(int id);

        Task<string> GetInvestigators();

        Task<string> GetAssessment(string complaintNo);

        Task<string> GetReviewList(ReportParams model);
    }
}