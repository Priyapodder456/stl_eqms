using EQMS.Domain.ViewModels.Security;
using EQMS.Utility.Static;
using EQMS.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EQMS.Service.Interface.Security;

namespace EQMS.Web.Areas.Security.Controllers
{
    [Area("Security")]
    [Authorize]
    public class UserPasswordsController : Controller
    {
        private IUserPasswordService _service;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private ILogError _logError;
        public UserPasswordsController(IUserPasswordService service, ILogError logError, IWebHostEnvironment hostingEnvironment)
        {
            _service = service;
            _logError = logError;
            _hostingEnvironment = hostingEnvironment;

        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<string> GetUsers()
        {
            return await _service.GetUsers();
        }

        [HttpPost]
        public async Task<string> GetPassword(int userId)
        {
            return await _service.GetPassword(userId);
        }

        [HttpPost]
        public async Task<Result> SaveChanges([FromBody] PasswordChangeModel model)
        {
            var result = new Result();
            try
            {
                model.Path = _hostingEnvironment.WebRootPath + "/Templates/EmailTemplate/AccountVerification_EmailTemplate.cshtml";
                await _service.ChangePassword(model);
                result.Success = true;
                result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
            }
            catch (Exception exp)
            {
                _logError.Error(exp);
                result.Success = false;
                result.Message = ResponseMessage.Get(exp);
            }
            return result;
        }
    }
}
