using EQMS.Domain.ViewModels.Security;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Service.Interface.Security
{
    public interface IMenuPermissionService
    {
        Task<MenuDistribution> LoadPermittedMenuByUserId(int id, int companyId);
        Task<List<PermittedMenu>> LoadLoadPermittedMenus(int companyId);

        string LoadUserDefaultPageById(int User_Id);
        string SearchableMenuLoad(string comp_id, string User_Id, string menu_name);
    }
}
