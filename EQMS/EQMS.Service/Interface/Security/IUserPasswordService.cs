using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Service.Interface.Security
{
    public interface IUserPasswordService : IBaseService<USER_INFO>
    {
        Task<string> GetUsers();
        Task<string> GetPassword(int userId);
        Task ChangePassword(PasswordChangeModel model);
    }
}
