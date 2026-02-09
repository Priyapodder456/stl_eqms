using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.Deviation
{
    public interface IInvestigationCapaService : IBaseService<DV_INVESTIGATION>
    {
        Task<string> GetDeviationList(string userId);

        Task<string> GetReviewData(string deviationNo, string userId);
        Task<string> GetInvestigationDetails(string deviationNo);
        Task<string> GetPartialData(string deviationNo);

        Task<string> GetDeviationRaiser();

        Task<string> GetFunctionalApprover(string id);

        Task<string> GetCapa(string id);

        Task Add(DV_INVESTIGATION model);

        Task Update(DV_INVESTIGATION model);

        Task<string> GetFilteredReview(ReportParams model, int userId);

        //Task<string> GetFilteredReview(ReportParams model);
        Task DeleteAttachment(int aTTACHMENT_ID);
    }
}