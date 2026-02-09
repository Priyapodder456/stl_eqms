using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.QMS
{
    public interface IComplaintService : IBaseService<CUSTOMER_COMPLAINT>
    {
        Task<string> GetComplaintNo();

        Task<string> Get(string complaintNo);

        Task<string> GetComplaintList(string userId);

        Task Add(CUSTOMER_COMPLAINT complaint);

        Task Update(CUSTOMER_COMPLAINT complaint);

        Task DeleteAttachment(int id);

        Task<string> GetInvestigators();

        Task<string> GetComplaints(ReportParams model);

        Task<string> GetGroupMail();

    }
}