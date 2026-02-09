using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels.Security;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.Security;
using EQMS.Utility;
using EQMS.Utility.Static;
using System.Data;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace EQMS.Service.Implementation.Security
{
    public class UserService : IUserService
    {
        private readonly IHttpContextAccessor _httpAccesson;
        private readonly ICommonServices _commonService;
        private readonly IEmailService _EmailService;

        public UserService(IHttpContextAccessor _httpContext, IConfiguration connstring, ICommonServices commonServices, IEmailService EmailService)
        {
            this._httpAccesson = _httpContext;
            _commonService = commonServices;
            _EmailService = EmailService;
        }

        private string UserQuery() => "Select  u.User_Id Id, u.User_Name Name, u.Unit_ID DepotId, c.Unit_Type UnitType, u.User_Type  UserType, c.Company_Id CompanyId, u.Email, c.Company_Name from User_Info u left outer join Company_Info c on c.Company_Id = u.Company_id Where u.Email = :param1";

        private string UserQuery4() => @"SELECT u.User_Id Id,
               u.User_Name Name,
               u.USER_PASSWORD,
               u.Depot_ID,
               u.User_Type_ID,
               u.Company_Id,
               u.employee_name,
               u.employee_id,
               u.Email,
               c.Company_Name,
               d.Depot_NAME,
               d.DEPOT_CODE,
               concat_role_id(u.user_id) ROLE_NAME
          FROM User_Info u
               LEFT OUTER JOIN Depot_Info d ON d.Depot_Id = u.Depot_Id
               LEFT OUTER JOIN Company_Info c ON c.Company_Id = u.Company_Id
        WHERE     u.User_Name = :param1
               AND u.Company_id = :param2
               AND u.STATUS = 'Active'";

        private string UserQuery2() => "Select  User_Id from User_Info Where User_Name = :param1 AND  USER_PASSWORD = :param2";

        private string UserQuery3() => "Select  COMPANY_ID FROM USER_INFO Where USER_ID= :param1";

        public DataTable GetUserByEmailDataTable(string Email) => _commonService.GetDataTable(UserQuery(), _commonService.AddParameter(new string[] { Email }));

        public DataTable GetUserByEmailAndCompanyDataTable(string UserName, int CompanyId) => _commonService.GetDataTable(UserQuery4(), _commonService.AddParameter(new string[] { UserName, CompanyId.ToString() }));

        public DataTable CheckValidUserDataTable(string Username, string Password) => _commonService.GetDataTable(UserQuery2(), _commonService.AddParameter(new string[] { Username, Password }));

        public DataTable GetUserByUseridDataTable(int UserId) => _commonService.GetDataTable(UserQuery3(), _commonService.AddParameter(new string[] { UserId.ToString() }));

        public Auth GetUserByEmail(string Email)
        {
            Auth auth = new Auth();
            DataTable userData = GetUserByEmailDataTable(Email);

            if (userData != null && userData.Rows.Count > 0)
            {
                auth.Email = userData.Rows[0]["Email"].ToString();
                auth.UserName = userData.Rows[0]["Name"].ToString();
                auth.UserId = Convert.ToInt32(userData.Rows[0]["Id"]);
                auth.CompanyId = Convert.ToInt32(userData.Rows[0]["CompanyId"]);
                auth.CompanyName = userData.Rows[0]["Company_Name"].ToString();

                auth.DepotId = Convert.ToInt32(userData.Rows[0]["Depot_Id"]);
                auth.UnitType = userData.Rows[0]["UnitType"].ToString();
                auth.UserType = userData.Rows[0]["UserType"].ToString();
                auth.DistributorId = 1;
                return auth;
            }
            return null;
        }

        public Auth GetUserByEmailAndCompany(string userName, int companyId)
        {
            Auth auth = new Auth();
            DataTable userData = GetUserByEmailAndCompanyDataTable(userName, companyId);

            if (userData != null && userData.Rows.Count > 0)
            {
                auth.Email = userData.Rows[0]["Email"].ToString();
                auth.UserName = userData.Rows[0]["Name"].ToString();
                auth.EmployeeName = userData.Rows[0]["Employee_Name"].ToString();
                auth.EmployeeId = userData.Rows[0]["EMPLOYEE_ID"].ToString();
                auth.UserId = Convert.ToInt32(userData.Rows[0]["Id"]);
                auth.CompanyId = Convert.ToInt32(userData.Rows[0]["Company_Id"]);
                auth.CompanyName = userData.Rows[0]["Company_Name"].ToString();
                auth.DepotName = userData.Rows[0]["Depot_Name"].ToString();
                auth.DepotCode = userData.Rows[0]["DEPOT_CODE"].ToString();

                auth.Password = userData.Rows[0]["USER_PASSWORD"].ToString();

                auth.DepotId = Convert.ToInt32(userData.Rows[0]["Depot_Id"]);

                auth.UserType = userData.Rows[0]["USER_TYPE_ID"].ToString();
                auth.RoleName = userData.Rows[0]["ROLE_NAME"].ToString();
                auth.DistributorId = 1;
                return auth;
            }
            return null;
        }

        public bool IsValidUser(string Username, string Password, int CompanyId, string HashPass)
        {
            //DataTable IsValidUser = CheckValidUserDataTable( db, Email, _commonService.Decrypt(Password));
            DataTable IsValidUser = CheckValidUserDataTable(Username, _commonService.Encrypt(Password));
            string decryptValue = _commonService.Decrypt(HashPass);
            if (Password == decryptValue)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //----------------------------- User Function -----------------------------------------

        private string UserAccordingToCompany() => @"Select  distinct  ROW_NUMBER() OVER(ORDER BY  u.USER_ID ASC) AS ROW_NO,
                                         u.USER_TYPE
                                        ,u.USER_NAME
                                        ,u.USER_ID
                                        ,u.DEPOT_ID
                                        ,u.ENTERED_DATE
                                        ,u.EMPLOYEE_ID
                                        ,u.EMAIL
                                        ,u.COMPANY_ID
                                        ,c.COMPANY_NAME
                                        from User_Info u
                                        inner join Company_Info c on c.Company_Id = u.Company_id AND C.UNIT_ID = U.UNIT_ID
                                        Where u.Company_ID = :param1";

        private string GetUsers_Query() => @"SELECT DISTINCT 
                    ROW_NUMBER() OVER(ORDER BY U.USER_ID ASC) AS ROW_NO,
                    U.USER_TYPE_ID,
                    U.USER_NAME,
                    U.USER_ID,
                    U.DEPOT_ID,
                    U.ENTERED_DATE,
                    U.EMPLOYEE_ID,
                    U.EMPLOYEE_NAME,
                    U.EMAIL,
                    U.COMPANY_ID,
                    U.USER_PASSWORD,
                    C.COMPANY_NAME,
                    UI.DEPOT_NAME,
                    U.STATUS,
                    U.DESIGNATION,
                    U.DEPARTMENT,
                    FN_USER_TYPE(U.USER_TYPE_ID) USER_TYPE
                    FROM USER_INFO U
                    LEFT JOIN COMPANY_INFO C ON C.COMPANY_ID = U.COMPANY_ID 
                    LEFT JOIN DEPOT_INFO UI ON UI.DEPOT_ID = U.DEPOT_ID
                    ORDER BY U.USER_ID";

        private string GetEmployeeByEmployeeId() => @"Select EMPLOYEE_ID, EMPLOYEE_ID, EMPLOYEE_NAME, EMPLOYEE_STATUS, COMPANY_ID from Employee_Info where Employee_Id = :param1 ";

        private string GetUsersByCompany() => @"SELECT  DISTINCT  
                        ROW_NUMBER() OVER(ORDER BY  U.USER_ID ASC) AS ROW_NO,
                        U.USER_TYPE_ID
                        ,U.USER_NAME
                        ,U.USER_ID
                        ,U.DEPOT_ID
                        ,U.ENTERED_DATE
                        ,U.EMPLOYEE_ID
                        ,U.EMAIL
                        ,U.COMPANY_ID
                        ,U.USER_PASSWORD
                        ,C.COMPANY_NAME
                        ,UI.DEPOT_NAME
                        FROM USER_INFO U
                        LEFT JOIN COMPANY_INFO C ON C.COMPANY_ID = U.COMPANY_ID
                        LEFT JOIN DEPOT_INFO UI ON UI.DEPOT_ID = U.DEPOT_ID
                        WHERE U.COMPANY_ID = :param1";

        private string GetNewUSER_IDQuery() => "SELECT NVL(MAX(USER_ID),0) + 1 USER_ID  FROM USER_INFO";

        private string AddOrUpdatyeInsertQuery() => @"INSERT INTO USER_INFO (
                     USER_ID
                    ,USER_TYPE_ID
                    ,USER_PASSWORD
                    ,USER_NAME
                    ,DEPOT_ID
                    ,ENTERED_TERMINAL
                    ,ENTERED_DATE
                    ,ENTERED_BY
                    ,EMPLOYEE_ID
                    ,EMAIL
                    ,STATUS
                    ,COMPANY_ID
                    ,EMPLOYEE_NAME
                    ,DEPARTMENT
                    ,DESIGNATION
                    )
            VALUES(:param1, 
                    :param2, 
                    :param3, 
                    :param4, 
                    :param5, 
                    :param6, 
                    TO_DATE(:param7, 'DD/MM/YYYY HH:MI:SS AM'), 
                    :param8, 
                    :param9, 
                    :param10, 
                    :param11,
                    :param12,
                    :param13,
                    :param14,
                    :param15
                    )";


        private string AddOrUpdateUpdateQuery() => @"UPDATE USER_INFO SET
                                USER_TYPE_ID = :param2,
                                Updated_By= :param3, 
                                Updated_Date= TO_DATE(:param4, 'DD/MM/YYYY HH:MI:SS AM'), 
                                Updated_Terminal= :param5 , 
                                USER_NAME = :param6, 
                                EMAIL = :param7,
                                STATUS = :param8,
                                DEPOT_ID = :param9,
                                EMPLOYEE_ID = :param10,
                                EMPLOYEE_NAME = :param11,
                                DEPARTMENT = :param12,
                                DESIGNATION = :param13
                                WHERE USER_ID = :param1";

        private string UpdateUniqueKeyByUser() => @"UPDATE USER_INFO SET UNIQUEACCESSKEY = :param1 WHERE USER_ID = :param2";

        private string UpdatePassWordAndKeyByUser() => @"UPDATE USER_INFO SET UNIQUEACCESSKEY = :param1, USER_PASSWORD = :param3 WHERE USER_ID = :param2";

        public DataTable GetUserByCompanyDataTable(string Company) => _commonService.GetDataTable(UserAccordingToCompany(), _commonService.AddParameter(new string[] { Company }));

        public string GetUsers() => _commonService.DataTableToJSON(_commonService.GetDataTable(GetUsers_Query(), _commonService.AddParameter(new string[] { })));

        public DataTable GetEmployeeByEmployeeId(int EmployeeId) => _commonService.GetDataTable(GetEmployeeByEmployeeId(), _commonService.AddParameter(new string[] { EmployeeId.ToString() }));

        public DataTable GetUsersByCompanyDataTable(int CompanyId) => _commonService.GetDataTable(GetUsersByCompany(), _commonService.AddParameter(new string[] { CompanyId.ToString() }));

        public string GetUsersByCompany(int CompanyId) => _commonService.DataTableToJSON(_commonService.GetDataTable(GetUsersByCompany(), _commonService.AddParameter(new string[] { CompanyId.ToString() })));

        public string GetUserByCompanyJsonList(string Company) => _commonService.DataTableToJSON(GetUserByCompanyDataTable(Company));

        public async Task<string> AddOrUpdate(USER_INFO model, string Path)
        {
            if (model == null)
            {
                return "No data provided to insert!!!!";
            }
            else
            {
                List<QueryPattern> listOfQuery = new List<QueryPattern>();
                try
                {
                    if (model.USER_ID == 0)
                    {
                        EmailConfiguration emailConfiguration = new EmailConfiguration();

                        //if (model.USER_TYPE == "")
                        //{
                        //    model.USER_TYPE = UserType.General;
                        //}

                        RandomStringGenerator generator = new RandomStringGenerator();
                        model.USER_ID = _commonService.GetMaximumNumber<int>(GetNewUSER_IDQuery(), _commonService.AddParameter(new string[] { }));

                        //model.USER_NAME = dataTable.Rows[0]["EMPLOYEE_NAME"].ToString();
                        model.COMPANY_ID = 1; //model.COMPANY_ID == 0 ? Convert.ToInt32(dataTable.Rows[0]["COMPANY_ID"].ToString()) : model.COMPANY_ID;
                        model.DEPOT_ID = model.DEPOT_ID;
                        emailConfiguration.EmailBody_Password = generator.RandomPassword(8);

                        model.USER_PASSWORD = _commonService.Encrypt(emailConfiguration.EmailBody_Password);

                        listOfQuery.Add(_commonService.AddQuery(AddOrUpdatyeInsertQuery(), _commonService.AddParameter(new string[] {
                            model.USER_ID.ToString(),
                            model.USER_TYPE_ID?.ToString(),
                            model.USER_PASSWORD.ToString(),
                            model.USER_NAME,
                            model.DEPOT_ID.ToString(),
                            model.ENTERED_TERMINAL,
                            model.ENTERED_DATE?.ToString("dd/MM/yyyy hh:mm:ss tt"),
                            model.ENTERED_BY.ToString(),
                            model.EMPLOYEE_ID,
                            model.EMAIL,
                            model.STATUS,
                            model.COMPANY_ID.ToString(),
                            model.EMPLOYEE_NAME,
                            model.DEPARTMENT,
                            model.DESIGNATION
                        })));

                        model.UNIQUEACCESSKEY = generator.RandomPassword(12);

                        listOfQuery.Add(_commonService.AddQuery(UpdateUniqueKeyByUser(), _commonService.AddParameter(new string[]
                                {model.UNIQUEACCESSKEY, model.USER_ID.ToString()})));

                        emailConfiguration.Subject = "Email and User Account Verification";
                        emailConfiguration.ToEmail = model.EMAIL;
                        emailConfiguration.Title = "Email Verification";
                        emailConfiguration.EmailBody_UserName = model.USER_NAME;
                        emailConfiguration.EmailBody = "A unique link to reset your password has been generated for you. Please Login By Using Following Link ( User Name: " + emailConfiguration.EmailBody_UserName + " and Password: " + emailConfiguration.EmailBody_Password + " (Auto Generated)) and Change your password.";

                        emailConfiguration.EmailBody_PageLink = _httpAccesson.HttpContext.Request.Scheme + "://" + _httpAccesson.HttpContext.Request.Host + "/Security/User/AccountVerification?UniqueId=" + model.UNIQUEACCESSKEY;
                        emailConfiguration.Body = _EmailService.BodyReader(emailConfiguration, Path);

                        await _EmailService.SendEmailAsync(emailConfiguration);
                    }
                    else
                    {
                        listOfQuery.Add(_commonService.AddQuery(AddOrUpdateUpdateQuery(),
                            _commonService.AddParameter(new string[] {
                                model.USER_ID.ToString(),
                                model.USER_TYPE_ID.ToString(),
                                model.UPDATED_BY,
                                model.UPDATED_DATE?.ToString("dd/MM/yyyy hh:mm:ss tt"),
                                model.UPDATED_TERMINAL,
                                model.USER_NAME,
                                model.EMAIL,
                                model.STATUS,
                                model.DEPOT_ID.ToString(),
                                model.EMPLOYEE_ID,
                                model.EMPLOYEE_NAME,
                                model.DEPARTMENT,
                                model.DESIGNATION
                            })));
                    }
                    await _commonService.SaveChangesAsyn(listOfQuery);

                    return "1";
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
        }

        public int GetCompanyIdByUserId(int userId)
        {
            int result = 0;
            DataTable userData = GetUserByUseridDataTable(userId);

            if (userData != null && userData.Rows.Count > 0)
            {
                return Convert.ToInt32(userData.Rows[0]["COMPANY_ID"].ToString());
            }
            return result;
        }

        //-------------------------Default Page--------------------------------------
        private string LoadSearchableDefaultPagesQuery() => @"SELECT  M.MENU_ID, M.MENU_NAME || ' (' || M.CONTROLLER || '/' || M.ACTION || ')' DEFAULTPAGE
                              FROM MENU_CONFIGURATION M WHERE COMPANY_ID = :param1 AND M.STATUS = 'Active'
                              AND M.MENU_ID = :param2";

        private string LoadDefaultPagesQuery() => @"Select distinct U.EMPLOYEE_ID,   D.ID,D.MENU_ID,D.COMPANY_ID,D.USER_ID, U.USER_NAME USER_NAME,
                               M.MENU_NAME || ' (' || M.CONTROLLER || '/' || M.ACTION || ')' MENU_NAME, TO_CHAR(D.ENTERED_DATE, 'YYYY-MM-DD') ENTERED_DATE
                               From USER_DEFAULT_PAGE D, Menu_Configuration M, Company_Info c,  User_info u
                               Where D.COMPANY_ID = :param1 and M.MENU_ID = D.MENU_ID And c.COMPANY_ID = D.COMPANY_ID And U.USER_ID = D.USER_ID";

        private string AddOrUpdateDefaultInsertPage() => @"INSERT INTO USER_DEFAULT_PAGE (
                           ID,
                           USER_ID,
                           COMPANY_ID,
                           MENU_ID,
                           ENTERED_DATE,
                           ENTERED_BY,
                           ENTERED_TERMINAL
                          )
                          VALUES(:param1 ,:param2  ,:param3  ,:param4, TO_DATE(:param5, 'DD/MM/YYYY HH:MI:SS AM'),  :param6,:param7 )";

        private string AddOrUpdateDefaultUpdatePage() => @"UPDATE  USER_DEFAULT_PAGE SET MENU_ID = :param1,
                           UPDAETD_DATE = TO_DATE(:param2, 'DD/MM/YYYY HH:MI:SS AM'),
                           UPDATED_BY = :param3,
                           UPDATED_TERMINAL, = :param4
                           Where ID = :param5";

        private string UpdateUserStatusQuery() => @"UPDATE  USER_INFO SET STATUS = 'Active'

                           Where USER_ID = :param1";

        private string DeletePreviousDefaultQuery() => @"DELETE from USER_DEFAULT_PAGE Where User_ID = :param1";

        private string GetNewUSER_DEFAULT_PAGEIDQuery() => "SELECT NVL(MAX(ID),0) + 1 USER_ID  FROM USER_DEFAULT_PAGE";

        public async Task<string> LoadSearchableDefaultPages(int companyId, string defaultpage) => _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(LoadSearchableDefaultPagesQuery(), _commonService.AddParameter(new string[] { companyId.ToString(), defaultpage })));

        public async Task<string> LoadDefaultPages(int companyId) => _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(LoadDefaultPagesQuery(), _commonService.AddParameter(new string[] { companyId.ToString() })));

        public async Task<string> AddOrUpdateDefaultPage(USER_DEFAULT_PAGE model)
        {
            if (model == null)
            {
                return "No data provided to insert!!!!";
            }
            else
            {
                List<QueryPattern> listOfQuery = new List<QueryPattern>();
                try
                {
                    if (model.ID == 0)
                    {
                        model.ID = _commonService.GetMaximumNumber<int>(GetNewUSER_DEFAULT_PAGEIDQuery(), _commonService.AddParameter(new string[] { }));
                        listOfQuery.Add(_commonService.AddQuery(DeletePreviousDefaultQuery(), _commonService.AddParameter(new string[]
                        {
                           model.USER_ID.ToString(),
                        })));
                        listOfQuery.Add(_commonService.AddQuery(AddOrUpdateDefaultInsertPage(), _commonService.AddParameter(new string[]
                        {
                            model.ID.ToString(), model.USER_ID.ToString(), model.COMPANY_ID.ToString(), model.MENU_ID.ToString(),model.ENTERED_DATE?.ToString("dd/MM/yyyy hh:mm:ss tt"), model.ENTERED_BY.ToString(),model.ENTERED_TERMINAL
                        })));
                    }
                    else
                    {
                        listOfQuery.Add(_commonService.AddQuery(AddOrUpdateDefaultUpdatePage(),
                            _commonService.AddParameter(new string[] { model.MENU_ID.ToString(), model.UPDATED_DATE?.ToString("dd/MM/yyyy hh:mm:ss tt"), model.UPDATED_BY, model.UPDATED_TERMINAL, model.ID.ToString()
                            })));
                    }

                    await _commonService.SaveChangesAsyn(listOfQuery);
                    return "1";
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
        }

        public USER_INFO IsVerified(string UniquKey)
        {
            USER_INFO auth = new USER_INFO();
            DataTable dataTable = _commonService.GetDataTable("SELECT USER_ID, USER_NAME, EMPLOYEE_ID FROM USER_INFO Where UNIQUEACCESSKEY = :param1", _commonService.AddParameter(new string[] { UniquKey }));
            if (dataTable.Rows.Count > 0)
            {
                auth.USER_ID = Convert.ToInt32(dataTable.Rows[0]["USER_ID"]);
                auth.USER_NAME = dataTable.Rows[0]["USER_NAME"].ToString();

                auth.EMPLOYEE_ID = dataTable.Rows[0]["EMPLOYEE_ID"].ToString();
                List<QueryPattern> listOfQuery = new List<QueryPattern>();

                listOfQuery.Add(_commonService.AddQuery(UpdateUserStatusQuery(),
                            _commonService.AddParameter(new string[] { auth.USER_ID.ToString()
                            })));
                _commonService.SaveChanges(listOfQuery);
                return auth;
            }

            return new USER_INFO();
        }

        //-----------------User password Update--------------------------

        private string UpdatePassword() => @"UPDATE USER_INFO SET USER_PASSWORD =:param1  WHERE USER_ID = :param2";

        public async Task<string> UpdateUserPassword(PasswordChangeModel changeModel)
        {
            if (changeModel.Password == changeModel.PasswordCopy && changeModel.USER_ID != 0)
            {
                List<QueryPattern> listOfQuery = new List<QueryPattern>();

                listOfQuery.Add(_commonService.AddQuery(UpdatePassword(),
                            _commonService.AddParameter(new string[] { _commonService.Encrypt(changeModel.Password), changeModel.USER_ID.ToString()
                            })));
                if (changeModel.MailCredential == true)
                {
                    EmailConfiguration emailConfiguration = new EmailConfiguration();
                    emailConfiguration.Subject = "Password Update Credential";
                    emailConfiguration.ToEmail = changeModel.Email;
                    emailConfiguration.Title = "Password Update Credential";

                    emailConfiguration.EmailBody_UserName = changeModel.User_Name;
                    emailConfiguration.EmailBody_PageLink = _httpAccesson.HttpContext.Request.Scheme + "://" + _httpAccesson.HttpContext.Request.Host + "/Security/Login/Index";
                    emailConfiguration.EmailBody_Password = changeModel.Password;

                    emailConfiguration.EmailBody = "You have succesfully updated your password. Please Login By Using Following Credential ( User Name: " + emailConfiguration.EmailBody_UserName + " and Password: " + emailConfiguration.EmailBody_Password + ")";

                    emailConfiguration.Body = _EmailService.BodyReader(emailConfiguration, changeModel.Path);
                    await _EmailService.SendEmailAsync(emailConfiguration);
                }
                await _commonService.SaveChangesAsyn(listOfQuery);

                return "Password Changed successfully!!";
            }

            return "Password does not match. Please try again";
        }

        public async Task<string> ForgetPasswordVerify(PasswordChangeModel model)
        {
            if (model.USER_ID > 0)
            {
                List<QueryPattern> listOfQuery = new List<QueryPattern>();

                EmailConfiguration emailConfiguration = new EmailConfiguration();
                RandomStringGenerator generator = new RandomStringGenerator();

                emailConfiguration.EmailBody_Password = generator.RandomPassword(8);

                string USER_PASSWORD = _commonService.Encrypt(emailConfiguration.EmailBody_Password);

                string UniqueKey = generator.RandomPassword(12);

                listOfQuery.Add(_commonService.AddQuery(UpdatePassWordAndKeyByUser(), _commonService.AddParameter(new string[]
              { UniqueKey, model.USER_ID.ToString(), USER_PASSWORD})));
                emailConfiguration.Subject = "Email and User Account Verification";
                emailConfiguration.ToEmail = model.Email;
                emailConfiguration.Title = "Email Verification";
                emailConfiguration.EmailBody_UserName = model.User_Name;
                emailConfiguration.EmailBody_PageLink = _httpAccesson.HttpContext.Request.Scheme + "://" + _httpAccesson.HttpContext.Request.Host + "/Security/User/AccountVerification?UniqueId=" + UniqueKey;
                emailConfiguration.EmailBody = "A unique link to reset your password has been generated for you. Please Login By Using Following Link ( User Name: " + emailConfiguration.EmailBody_UserName + " and Password: " + emailConfiguration.EmailBody_Password + " (Auto Generated)) and Change your password.";

                emailConfiguration.Body = _EmailService.BodyReader(emailConfiguration, model.Path);

                await _EmailService.SendEmailAsync(emailConfiguration);

                await _commonService.SaveChangesAsyn(listOfQuery);

                return "Please check your email and follow the steps as instructed. Thank you.";
            }
            else
            {
                return "Please Enter Valid Email Address!";
            }
        }

        public async Task<string> GetByType(string typeId)
        {
            var sql = @"SELECT USER_ID,
                   EMAIL,
                   USER_NAME,
                   USER_TYPE_ID,
                   NVL(DESIGNATION, '') DESIGNATION,
                   EMPLOYEE_ID,
                   EMPLOYEE_NAME,
                   DEPARTMENT
              FROM USER_INFO";

            //@"WHERE :param1 IN (WITH RWS
            //                        AS (SELECT USER_ID, USER_TYPE_ID STR
            //                              FROM USER_INFO
            //                             WHERE USER_TYPE_ID IS NOT NULL)
            //                       SELECT REGEXP_SUBSTR (STR,
            //                                             '[^,]+',
            //                                             1,
            //                                             LEVEL)
            //                                 USER_TYPE_ID
            //                         FROM RWS
            //                        WHERE RWS.USER_ID = A.USER_ID
            //                   CONNECT BY LEVEL <=
            //                                   LENGTH (STR)
            //                                 - LENGTH (REPLACE (STR, ','))
            //                                 + 1)";

            var users = (await _commonService.GetDataTableAsyn(sql, _commonService.AddParameter(new string[] { typeId })))
                    .ToList<USER_INFO>()
                    .OrderBy(e => e.EMPLOYEE_NAME).ToList();

            if (typeId != "All")
            {
                users = users
                .Where(e => !string.IsNullOrEmpty(e.USER_TYPE_ID) && e.USER_TYPE_ID.Split(",").Any(x => x.Equals(typeId)))
                .OrderBy(e => e.EMPLOYEE_NAME)
                .ToList();
            }

            return JsonSerializer.Serialize(users.Select(e => new
            {
                e.USER_ID,
                e.EMPLOYEE_ID,
                e.EMPLOYEE_NAME,
                e.USER_NAME,
                DESIGNATION = string.IsNullOrEmpty(e.DESIGNATION)? "--": e.DESIGNATION,
                e.EMAIL,
                e.USER_TYPE_ID,
                e.DEPARTMENT
            }));
        }
    }
}