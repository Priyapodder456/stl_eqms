using EQMS.Domain.Common;
using EQMS.Domain.Entities;

namespace EQMS.Service.Interface.ChangeControl
{
    public interface IRaiseCCService : IBaseService<CC_RAISE>
    {
        Task<string> TypeOfChangeList();

        Task<string> LocationOfChangeList();
        Task<string> GetNatureOfChange();

        Task<string> GetRaiseCC(string raiseCCNo);

        Task Add(CC_RAISE model);

        Task DeleteAttachment(int id);

        Task<string> GetCCRaises(ReportParams model);

        Task Update(CC_RAISE model);
    }
}