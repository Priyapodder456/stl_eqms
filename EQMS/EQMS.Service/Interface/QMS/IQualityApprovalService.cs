using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.QMS
{
    public interface IQualityApprovalService : IBaseService<QUALITY_APROVAL>
    {
        Task<string> GetComplaintList(string userId);

        Task<string> GetQualityApproval(string complaintNo);

        Task<string> GetList(ReportParams model);
        Task Update(QUALITY_APROVAL model);
        Task SendMailAndNotification(QUALITY_APROVAL model);
    }
}