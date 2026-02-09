using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels.Security;
using EQMS.Repository.UnitOfWork;
using EQMS.Repository;
using EQMS.Service.Interface.Security;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EQMS.Repository.Interface;
using EQMS.Utility;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Service.Implementation.Security
{
    public class UserPasswordService : BaseService<USER_INFO>, IUserPasswordService
    {
        private readonly ICommonServices _commonServices;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<USER_INFO> _repository;
        private readonly IHttpContextAccessor _httpAccesson;
        private readonly IEmailService _emailService;

        public UserPasswordService(IUnitOfWork unitOfWork, ICommonServices commonService,
            IHttpContextAccessor httpAccesson, IEmailService emailService)
            : base(unitOfWork, commonService)
        {
            _commonServices = commonService;
            _unitOfWork = unitOfWork;
            _repository = _unitOfWork.Repository<USER_INFO>();
            _httpAccesson = httpAccesson;
            _emailService = emailService;
        }

        public async Task<string> GetUsers()
        {
            var query = @"SELECT USER_ID,
                   USER_NAME,
                   EMPLOYEE_NAME,
                   USER_PASSWORD,
                   DESIGNATION,
                   EMPLOYEE_ID
              FROM USER_INFO";

            return _commonServices.DataTableToJSON(await _commonServices.GetDataTableAsyn(query));
        }

        public async Task<string> GetPassword(int userId)
        {
            //await ChangeAllPassword();
            var password = await _repository.Get()
                .Where(e => e.USER_ID == userId)
                .Select(e => e.USER_PASSWORD)
                .FirstOrDefaultAsync();

            return _commonServices.Decrypt(password);
        }

        public async Task ChangePassword(PasswordChangeModel model)
        {
            var user = await _repository.Get()
                .Where(e => e.USER_ID == model.USER_ID)
                .FirstOrDefaultAsync();

            user.USER_PASSWORD = _commonServices.Encrypt(model.Password);
            _repository.Edit(user);
            await _unitOfWork.SaveChangesAsync();

            if (model.MailCredential)
            {
                try
                {
                    EmailConfiguration emailConfiguration = new EmailConfiguration();
                    emailConfiguration.Subject = "Password Update Credential";
                    emailConfiguration.ToEmail = user.EMAIL;
                    emailConfiguration.Title = "Password Update Credential";

                    emailConfiguration.EmailBody_UserName = user.USER_NAME;
                    emailConfiguration.EmailBody_PageLink = _httpAccesson.HttpContext.Request.Scheme + "://" + _httpAccesson.HttpContext.Request.Host + "/Security/Login/Index";
                    emailConfiguration.EmailBody_Password = model.Password;

                    emailConfiguration.EmailBody = "Your password have been succesfully updated. Please Login By Using Following Credential ( User Name: " + emailConfiguration.EmailBody_UserName + " and Password: " + emailConfiguration.EmailBody_Password + ")";

                    emailConfiguration.Body = _emailService.BodyReader(emailConfiguration, model.Path);
                    await _emailService.SendEmailAsync(emailConfiguration);
                }
                catch (Exception exp)
                {
                    throw new Exception("Cannot send email to user");
                }
            }
        }

        private async Task ChangeAllPassword()
        {
            var users = await _repository.Get().ToListAsync();
            foreach (var user in users)
            {
                user.USER_PASSWORD = _commonServices.Encrypt(user.USER_NAME + "@" + user.USER_PASSWORD);
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
