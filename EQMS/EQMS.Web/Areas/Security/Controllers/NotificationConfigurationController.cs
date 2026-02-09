using DocumentFormat.OpenXml.Spreadsheet;
using EQMS.Domain.Entities;
using EQMS.Service.Interface.Security;
using EQMS.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EQMS.Web.Areas.Security.Controllers
{
    [Area("Security")]
    [Authorize]
    public class NotificationConfigurationController : Controller
    {
        private readonly INotificationConfigurationService _service;
        private readonly ILogError _logError;
        public NotificationConfigurationController(INotificationConfigurationService service, ILogError logError)
        {
            _service = service;
            _logError = logError;
        }

        public IActionResult Index()
        {
            return View();
        }

        public Task<string> GetConfigurations()
        {
            return _service.GetConfigurations();
        }

        public Task<string> GetUsers()
        {
            return _service.GetUsers();
        }

        //public async Task<List<UserList>> GetUsers()
        //{
        //    return await _service.GetUsers();
        //}

        [HttpPost]
        public async Task<Result> AddOrUpdate([FromBody] List<NOTIFICATION_CONFIGURATION> list)
        {
            var result = new Result();
            try
            {
                await _service.AddOrUpdate(list);
                result.Success = true;
                result.Message = "Successfully Updated";
            }
            catch (Exception ex)
            {
                _logError.Error(ex);
                result.Success = false;
                result.Message = "Something went Wrong!";
            }
            return result;
        }
    }
}
