using EQMS.Domain.Common;

namespace EQMS.Service.Interface.QMS
{
    public interface IComplaintStatusService
    {
        Task<string> GetComplaints(ReportParams model);
        Task<string> GetComplaintNumbers();
        Task<string> GetManufacturingSites();
        Task<string> GetFunctionalApprover(string complaintNo);
        Task<string> GetQualityApprover(string complaintNo);
    }
}