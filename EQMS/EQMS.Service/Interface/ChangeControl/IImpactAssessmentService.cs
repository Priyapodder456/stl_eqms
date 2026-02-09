using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IImpactAssessmentService : IBaseService<CC_IMPACT_ASSESSMENT>
    {
        Task<string> GetRaiseCCList(string userId);
        Task<string> GetImpactAssessment(string raiseCCNo);
        Task<string> GetImpactAssessmentByUserId(string raiseCCNo, string id);
        Task Add(CC_IMPACT_ASSESSMENT model);
        Task Update(CC_IMPACT_ASSESSMENT model);
        Task<string> FilterAssessment(ReportParams model);
    }
}