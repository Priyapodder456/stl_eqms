using EQMS.Domain.Common;

namespace EQMS.Service.Interface.Deviation
{
    public interface IDeviationStatusService
    {
        Task<string> GetDeviations(ReportParams model);
        Task<string> GetCAPADeviationList(ReportParams model);

        Task<string> GetDeviationAreas();

        Task<string> GetLocations();

        Task<string> GetMarket();

        Task<string> DeviationNumbers();

        Task<string> GetFunctionalApprover(string deviationNo);

        Task<string> GetQualityApprover(string deviationNo);
    }
}