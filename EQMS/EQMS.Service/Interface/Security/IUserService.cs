using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Service.Interface.Security
{
    public interface IUserService
    {
        Auth GetUserByEmailAndCompany(string UserName, int CompanyId);

        Auth GetUserByEmail(string Email);
        int GetCompanyIdByUserId(int userId);

        bool IsValidUser(string Username, string password, int CompanyId, string HashPass);
        string GetUserByCompanyJsonList(string Company);
        Task<string> AddOrUpdate(USER_INFO model, string ServerPath);
        string GetUsers();
        Task<string> GetByType(string typeId);
        DataTable GetUsersByCompanyDataTable(int CompanyId);
        string GetUsersByCompany(int CompanyId);

        Task<string> LoadSearchableDefaultPages(int companyId, string defaultpage);
        Task<string> LoadDefaultPages(int companyId);
        Task<string> AddOrUpdateDefaultPage(USER_DEFAULT_PAGE model);
        Task<string> UpdateUserPassword(PasswordChangeModel changeModel);
        USER_INFO IsVerified(string UniquKey);
        Task<string> ForgetPasswordVerify(PasswordChangeModel changeModel);
    }
}
