using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.QMS
{
    public interface IComplaintReviewService : IBaseService<COMPLAINT_REVIEW>
    {
        Task<string> GetReview(string complaintNo);

        Task<string> GetComplaintList(string userId);

        Task<string> GetReviewList(ReportParams model);

        Task<string> GetInvestigator(string complaintNo);

        Task Add(COMPLAINT_REVIEW model);

        Task Update(COMPLAINT_REVIEW model);
    }
}