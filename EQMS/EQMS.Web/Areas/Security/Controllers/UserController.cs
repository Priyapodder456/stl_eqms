using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Service.Interface.Security;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using DocumentFormat.OpenXml.Wordprocessing;
using EQMS.Service.Interface;

namespace EQMS.Areas.Security.User.Controllers
{
    [Area("Security")]
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserService _service;
        private readonly IBaseService<USER_INFO> _baseService;
        private readonly ILogger<UserController> _logger;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ILogError _log;

        public UserController(IUserService service, ILogger<UserController> logger,
            IBaseService<USER_INFO> baseService, IWebHostEnvironment hostingEnvironment, 
            ILogError _log)
        {
            _service = service;
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _baseService = baseService;
            this._log = _log;
        }

        [HttpGet]
        public string GetUsername()
        {
            return User.GetUserName();
        }

        [HttpGet]
        public string GetEmployeename()
        {
            var userId = Convert.ToInt32(User.GetUserId());
            return _baseService.Get().Where(e => e.USER_ID == userId)
                .Select(e => e.EMPLOYEE_NAME + (string.IsNullOrEmpty(e.DESIGNATION)? "": ", " + e.DESIGNATION))
                .FirstOrDefault();
        }

        public IActionResult Index()
        {
            _logger.LogInformation("User Config(User/Index)  Page Has been accessed By " + User.GetUserName() + " (ID= " + User.GetUserId() + ")");
            return View();
        }

        public IActionResult DefaultPage()
        {
            _logger.LogInformation("User Config(User/DefaultPage)  Page Has been accessed By " + User.GetUserName() + " (ID= " + User.GetUserId() + ")");

            return View();
        }
        [HttpGet]
        public string LoadData()
        {
            int comp_id = Convert.ToInt32(User.Claims.FirstOrDefault(x => x.Type == ClaimsType.CompanyId)?.Value);
            var dd = _service.GetUsers();
            return dd;
        }

        [HttpGet]
        public async Task<string> GetUserByType(String typeId)
        {
            return await _service.GetByType(typeId);
        }

        [HttpPost]
        public async Task<JsonResult> AddOrUpdate([FromBody] USER_INFO model)
        {
            string result = "";

            if (model == null)
            {
                result = "No Changes Found!";
            }
            else
            {
                try
                {
                    if (model.USER_ID == 0)
                    {
                        model.ENTERED_BY = User.Claims.FirstOrDefault(c => c.Type == ClaimsType.UserId)?.Value;
                        model.ENTERED_DATE = DateTime.Now;
                        model.ENTERED_TERMINAL = HttpContext.Connection.RemoteIpAddress.ToString();
                        if (model.COMPANY_ID == 0)
                        {
                            model.COMPANY_ID = Convert.ToInt32(User.Claims.FirstOrDefault(x => x.Type == ClaimsType.CompanyId).Value);
                        }
                    }
                    else
                    {
                        model.UPDATED_BY = User.Claims.FirstOrDefault(c => c.Type == ClaimsType.UserId)?.Value;
                        model.UPDATED_DATE = DateTime.Now;
                        model.UPDATED_TERMINAL = HttpContext.Connection.RemoteIpAddress.ToString();
                    }
                    result = await _service.AddOrUpdate(model, _hostingEnvironment.WebRootPath + "/Templates/EmailTemplate/AccountVerification_EmailTemplate.cshtml");
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                    result = ex.Message;
                }
            }

            return Json(result);
        }


        //-------------------------Default Pages ------------------------------------------------------------------
        [HttpPost]
        public async Task<string> GetSearchableDefaultPages([FromBody] USER_DEFAULT_PAGE model)
        {
            int comp_id = model == null || model.COMPANY_ID == 0 ? Convert.ToInt32(User.Claims.FirstOrDefault(x => x.Type == ClaimsType.CompanyId).Value) : model.COMPANY_ID;
            return await _service.LoadSearchableDefaultPages(comp_id, model.MENU_ID.ToString());
        }

        [HttpPost]
        public async Task<string> LoadDefaultPages([FromBody] USER_DEFAULT_PAGE model)
        {
            int comp_id = model == null || model.COMPANY_ID == 0 ? Convert.ToInt32(User.Claims.FirstOrDefault(x => x.Type == ClaimsType.CompanyId).Value) : model.COMPANY_ID;
            return await _service.LoadDefaultPages(comp_id);
        }

        [HttpPost]
        public async Task<JsonResult> AddOrUpdateDefaultPage([FromBody] USER_DEFAULT_PAGE model)
        {
            string result = "";

            if (model == null)
            {
                result = "No Changes Found!";
            }
            else
            {
                try
                {
                    if (model.ID == 0)
                    {
                        model.ENTERED_BY = User.Claims.FirstOrDefault(c => c.Type == ClaimsType.UserId)?.Value;
                        model.ENTERED_DATE = DateTime.Now;
                        model.ENTERED_TERMINAL = HttpContext.Connection.RemoteIpAddress.ToString();
                        if (model.COMPANY_ID == 0)
                        {
                            model.COMPANY_ID = Convert.ToInt32(User.Claims.FirstOrDefault(x => x.Type == ClaimsType.CompanyId).Value);
                        }
                    }
                    else
                    {
                        model.UPDATED_BY = User.Claims.FirstOrDefault(c => c.Type == ClaimsType.UserId)?.Value;
                        model.UPDATED_DATE = DateTime.Now;
                        model.UPDATED_TERMINAL = HttpContext.Connection.RemoteIpAddress.ToString();
                    }

                    result = await _service.AddOrUpdateDefaultPage(model);
                }
                catch (Exception ex)
                {
                    result = ex.Message;
                }
            }

            return Json(result);
        }

        //---------------User Verification--------------------------------------------------
        [HttpGet]
        public IActionResult AccountVerification(Auth auth)
        {
            return View(_service.IsVerified(auth.UniqueId));
        }

        [HttpGet]
        public IActionResult PagePermissionNotice(Auth auth)
        {
            return View();
        }

        [HttpPost]
        public string LoadUsersByCompanyId([FromBody] USER_INFO model)
        {
            int comp_id = User.GetComapanyId();
            return _service.GetUsersByCompany(comp_id);
        }
    }
}