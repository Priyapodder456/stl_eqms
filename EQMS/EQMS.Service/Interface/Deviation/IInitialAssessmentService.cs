using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.Deviation
{
    public interface IInitialAssessmentService : IBaseService<DV_INITIAL_ASSESSMENT>
    {
        Task<string> GetDeviationList(int userId);

        Task<string> GetReviewData(string deviationNo);

        Task<string> GetDeviationRaiser();

        Task<string> GetAssessment(string deviationNo);

        Task Add(DV_INITIAL_ASSESSMENT model);

        Task Update(DV_INITIAL_ASSESSMENT model);

        Task<string> GetFilteredReview(ReportParams model, int userId);

        //Task<string> GetFilteredReview(ReportParams model);
        Task<string> GetInvestigationTeam(string deviationNo);

        Task<string> GetPrveDeviationNo(string deviationNo);
    }
}