using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.Deviation
{
    public interface IRaiseDeviationService : IBaseService<DV_RAISE>
    {
        Task<string> GetRaiseDv(string raiseDVNo);

        Task<string> GetDepartmentVw(string RAISE_BY);

        Task<string> GetDVRaiseNo();

        Task Add(DV_RAISE model);

        Task<ICollection<string>> Update(DV_RAISE model);

        Task<string> GetDVRaises(ReportParams model);

        Task<string> GetDeviationAreaList();
        Task<string> GetMeasurementUnit();

        Task<string> GetReviewData(string deviationNo);

        Task<string> GetFactory();

        Task<string> GetDeviation();

        Task<string> GetProduct();

        Task<string> GetManufacture();

        Task DeleteAttachment(int aTTACHMENT_ID);
    }
}