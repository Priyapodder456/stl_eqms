using EQMS.Domain.Common;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IChangeControlStatusService
    {
        public Task<string> Search(ReportParams model);
        public Task<string> GetCCRecords();
    }
}
