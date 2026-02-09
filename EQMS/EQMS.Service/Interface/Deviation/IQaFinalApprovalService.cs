using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.Deviation
{
    public interface IQaFinalApprovalService : IBaseService<DV_QA_FINAL_REVIEW>
    {
        Task<string> GetPendingDeviationList(string userId);

        Task<string> GetDetails(string deviationNo);

        Task Add(DV_QA_FINAL_REVIEW model);

        Task Update(DV_QA_FINAL_REVIEW model);

        Task<string> GetSearchData(ReportParams model);
    }
}