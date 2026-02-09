using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EQMS.Domain.Entities;
using EQMS.Service.Interface.Security;
using EQMS.Utility.Static;
using EQMS.Web.Common;

namespace EQMS.Areas.Security.Company.Controllers
{
    [Area("Security")]
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService _service;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(INotificationService service, ILogger<NotificationController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public string GetCompany() => User.Claims.FirstOrDefault(x => x.Type == ClaimsType.CompanyId).Value.ToString();

        public string GetCompanyName() => User.Claims.FirstOrDefault(x => x.Type == ClaimsType.CompanyName).Value.ToString();

        public string GetUser() => User.Claims?.FirstOrDefault(x => x.Type == ClaimsType.UserId)?.Value?.ToString();

        public string GetUnit() => User.Claims.FirstOrDefault(x => x.Type == ClaimsType.UnitId).Value.ToString();

        public string GetUnitName() => User.Claims.FirstOrDefault(x => x.Type == ClaimsType.UnitName).Value.ToString();

        [HttpGet]
        public async Task<string> NotificationLoad()
        {
            NOTIFICATION model = new NOTIFICATION();
            model.USER_ID = Convert.ToInt32(GetUser());
            var data = await _service.NotificationLoad(model);
            return data;
        }

        [HttpGet]
        public async Task<string> LoadData()
        {
            NOTIFICATION model = new NOTIFICATION();
            model.USER_ID = Convert.ToInt32(GetUser());
            var data = await _service.LoadData(model);
            return data;
        }

        [HttpPost]
        public async Task<string> Notification_Permitted_Users([FromBody] NOTIFICATION model)
        {
            model.COMPANY_ID = model.COMPANY_ID == 0 ? Convert.ToInt32(GetCompany()) : model.COMPANY_ID;
            model.UNIT_ID = model.UNIT_ID == 0 ? Convert.ToInt32(GetUnit()) : model.UNIT_ID;

            return await _service.Notification_Permitted_Users((int)model.NOTIFICATION_POLICY_ID, model.UNIT_ID, model.COMPANY_ID);
        }

        [HttpGet]
        public async Task<string> UpdateNotificationViewStatus(int ID)
        {
            NOTIFICATION model = new NOTIFICATION();
            model.NOTIFICATION_ID = ID;
            return await _service.UpdateNotificationViewStatus(model);
        }

        [HttpPost]
        public async Task<string> UpdateNotificationViewStatusByUser([FromBody] NOTIFICATION model)
        {
            model = new NOTIFICATION();
            model.USER_ID = Convert.ToInt32(GetUser());
            return await _service.UpdateNotificationViewStatusByUser(model);
        }

        [HttpPost]
        public async Task<string> MarkAsRead(int notificationId)
        {
            var model = new NOTIFICATION();
            model.NOTIFICATION_ID = notificationId;
            model.USER_ID = Convert.ToInt32(GetUser());
            return await _service.MarkAsRead(model);
        }


        [HttpPost]
        public async Task<JsonResult> AddOrUpdate([FromBody] NOTIFICATION model)
        {
            string result;

            if (model == null)
            {
                result = "No Changes Found!";
            }
            else
            {
                try
                {
                    model.COMPANY_ID = Convert.ToInt32(GetCompany());
                    model.UNIT_ID = Convert.ToInt32(GetUnit());
                    result = await _service.AddOrUpdateNotification(model);
                }
                catch (Exception ex)
                {
                    result = ex.Message;
                }
            }

            return Json(result);
        }

        public IActionResult List()
        {
            return View();
        }
    }
}