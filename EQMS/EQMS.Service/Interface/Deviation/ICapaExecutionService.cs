using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.Deviation
{
    public interface ICapaExecutionService : IBaseService<DV_CAPA_EXECUTION>
    {
        Task<string> GetDeviationList(int userId);

        Task<string> GetReviewData(string deviationNo);

        Task<string> GetCapa(string DEVIATION_NO);

        Task<string> GetDeviationRaiser();

        // Method for adding DV_CAPA_EXECUTION along with associated DV_CAPA_PLAN records
        Task Add(DV_CAPA_EXECUTION model, List<DV_CAPA_PLAN> capaPlans);

        // Method for updating DV_CAPA_EXECUTION along with associated DV_CAPA_PLAN records
        Task Update(DV_CAPA_EXECUTION model, List<DV_CAPA_PLAN> capaPlans);

        Task<string> GetFilteredReview(ReportParams model);

        Task DeleteAttachment(int aTTACHMENT_ID);
    }
}