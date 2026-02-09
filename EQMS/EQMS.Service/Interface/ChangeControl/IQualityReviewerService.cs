using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IQualityReviewerService : IBaseService<CC_QUALITY_FINAL_APPROVAL>
    {
        Task<string> GetImplementationRaiseList(string userId);
        Task<string> GetImplementationData(string raiseCCNo);
        Task<string> GetQualityReviewData(string raiseCCNo);
        Task<string> FilterQualityReviewList(ReportParams model);
        Task Add(CC_QUALITY_FINAL_APPROVAL model);
        Task Update(CC_QUALITY_FINAL_APPROVAL model);
    }
}