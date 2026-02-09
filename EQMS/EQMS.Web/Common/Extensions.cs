
using EQMS.Utility.Static;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EQMS.Web.Common
{
    public static class Extensions
    {
        public static string GetUserId(this ClaimsPrincipal user)
        {
            return user.Claims.FirstOrDefault(x => x.Type == ClaimsType.UserId)?.Value != null ? user.Claims.FirstOrDefault(x => 
            x.Type == ClaimsType.UserId).Value.ToString() : "";
        }
        public static string GetUserRole(this ClaimsPrincipal user)
        {
            return user.Claims.FirstOrDefault(x => x.Type == ClaimsType.UserRole)?.Value != null ? user.Claims.FirstOrDefault(x => x.Type == ClaimsType.UserRole).Value.ToString() : "";
        }
        public static string GetUserName(this ClaimsPrincipal user)
        {
            return (user.Claims.FirstOrDefault(x => x.Type == ClaimsType.UserName)?.Value) == null ? "Unknown User" : user.Claims.FirstOrDefault(x => x.Type == ClaimsType.UserName).Value.ToString();
        }
        public static string GetEmployeeName(this ClaimsPrincipal user)
        {
            return (user.Claims.FirstOrDefault(x => x.Type == ClaimsType.EmployeeName)?.Value) == null ? "Unknown User" : user.Claims.FirstOrDefault(x => x.Type == ClaimsType.EmployeeName).Value.ToString();
        }
        public static string GetEmployeeId(this ClaimsPrincipal user)
        {
            return (user.Claims.FirstOrDefault(x => x.Type == ClaimsType.EmployeeId)?.Value) == null ? "Unknown User" : user.Claims.FirstOrDefault(x => x.Type == ClaimsType.EmployeeId).Value.ToString();
        }
        public static string GetDepotCode(this ClaimsPrincipal user)
        {
            return user.Claims.FirstOrDefault(x => x.Type == ClaimsType.DepotCode)?.Value != null ? user.Claims.FirstOrDefault(x => x.Type == ClaimsType.DepotCode).Value.ToString() : "";
        }

        public static int GetComapanyId(this ClaimsPrincipal user)
        {
            return Convert.ToInt32(user.Claims.FirstOrDefault(x => x.Type == ClaimsType.CompanyId)?.Value);
        }

        public static int GetUnitId(this ClaimsPrincipal user)
        {
            return Convert.ToInt32(user.Claims.FirstOrDefault(x => x.Type == ClaimsType.DepotId)?.Value.ToString());
        }

        public static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();
            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }


    }
}
