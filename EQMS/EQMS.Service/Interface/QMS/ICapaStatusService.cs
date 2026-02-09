using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.QMS
{
    public interface ICapaStatusService : IBaseService<CA_PA>
    {
        Task<string> GetComplaintList(string userId);
        Task<string> GetCapaStatusReview(string complaintNo);

        Task<string> Search(ReportParams reportParams);
        Task UpdateCapa(CAPA_STATUS_REVIEW model, List<CUSTOMER_COMPLAINT_ATTACHMENT> attachments);
    }
}