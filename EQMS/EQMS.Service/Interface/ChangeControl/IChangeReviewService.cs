using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IChangeReviewService : IBaseService<CC_REVIEW>
    {
        Task<string> GetCCReview(string ccRaiseNo);
        Task<string> GetCCRaiseList(string userId);

        Task Add(CC_REVIEW model);

        Task<string> GetReviewList(ReportParams model);

        Task<string> GetAccessor(string ccRaiseNo);

        Task Update(CC_REVIEW model);
    }
}