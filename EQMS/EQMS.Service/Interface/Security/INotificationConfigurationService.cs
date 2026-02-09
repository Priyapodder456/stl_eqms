using System;
using EQMS.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Service.Interface.Security
{
    public interface INotificationConfigurationService : IBaseService<NOTIFICATION_CONFIGURATION>
    {
        Task<string> GetConfigurations();
        Task<string> GetUsers();
        //Task<List<UserList>> GetUsers();
        Task<string> GetEmails(int menuId);
        Task<List<string>> GetNotificationUsers(int menuId);
        Task AddOrUpdate(List<NOTIFICATION_CONFIGURATION> list);
    }
}

