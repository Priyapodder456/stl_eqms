using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.Deviation
{
    public interface ICapaFunctionalApprovalService : IBaseService<DV_FUNCTIONAL_APPROVAL>
    {
        Task<string> GetDeviationList(int userId);

        Task Add(DV_FUNCTIONAL_APPROVAL model);

        Task<ICollection<string>> Update(DV_FUNCTIONAL_APPROVAL model);

        Task<string> GetDeviationRaiser();

        Task<string> GetFilteredReview(ReportParams reportParams, int userId);

        Task<string> GetReviewData(string deviationNo, int userId);
        Task<string> GetFunctionalDetails(string deviationNo);
    }
}