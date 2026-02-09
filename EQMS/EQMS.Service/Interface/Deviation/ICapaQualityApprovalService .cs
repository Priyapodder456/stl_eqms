using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.Deviation
{
    public interface ICapaQualityApprovalService : IBaseService<DV_QUALITY_APPROVAL>
    {
        Task<string> GetDeviationList(string userId);

        Task Add(DV_QUALITY_APPROVAL model);

        Task<ICollection<string>> Update(DV_QUALITY_APPROVAL model);

        Task<string> GetDeviationRaiser();

        Task<string> GetFilteredReview(ReportParams reportParams, int userId);

        Task<string> GetReviewData(string deviationNo);
    }
}