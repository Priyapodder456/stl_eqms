using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Service.Implementation.ChangeControl;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EQMS.Web.Areas.ChangeControl.Controllers
{
    [Area("ChangeControl")]
    [Authorize]
    public class ChangePlanController : Controller
    {
        private readonly IChangePlanService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "attachments";

        public ChangePlanController(IChangePlanService service, ILogError logger, IWebHostEnvironment env)
        {
            _service = service;
            _logger = logger;
            _env = env;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<string> GetCCNumbers()
        {
            return await _service.GetCCNumbers(User.GetUserId());
        }

        [HttpGet]
        public async Task<string> GetFuncApprover(string ccRaiseNo)
        {
            return await _service.GetFuncApprover(ccRaiseNo);
        }

        [HttpGet]
        public async Task<string> GetActionSummery(string ccRaiseNo)
        {
            return await _service.GetActionSummery(ccRaiseNo);
        }

        [HttpPost]
        public async Task<Result<CC_CHANGE_PLAN>> AddOrUpdate(CC_CHANGE_PLAN model, List<IFormFile> files)
        {

            //if (!ModelState.IsValid)
            //{
            //    var err = ModelState.ErrorCount;
            //}
            var result = new Result<CC_CHANGE_PLAN>();
            try
            {
                var userId = Convert.ToInt32(User.GetUserId());
                if (files != null)
                {
                    model.CC_ATTACHMENTs = new List<CC_ATTACHMENT>();
                    var attachmentId = _service.GetLastId("CC_ATTACHMENT", "ATTACHMENT_ID");
                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            var filename = await FileManager.UploadFile(
                                Path.Combine(_env.WebRootPath, _folder), file);
                            //string s = Convert.ToBase64String(fileBytes);
                            if (string.IsNullOrWhiteSpace(filename))
                            {
                                result.Success = false;
                                result.Message = "Invalid file type";
                                return result;
                            }
                            var attachment = new CC_ATTACHMENT
                            {
                                ATTACHMENT_ID = ++attachmentId,
                                ATTACHMENT_DATE = DateTime.Now,
                                //ATTACHMENT_FILE = fileBytes,
                                ATTACHMENT_NAME = file.FileName,
                                ATTACHMENT_LINK = Path.Combine("\\", _folder, filename),
                                ATTACHMENT_FROM = "ChangePlan",
                                CC_RAISE_NO = model.CC_RAISE_NO,
                                USER_ID = userId,
                                ENTERED_BY = userId,
                                ENTERED_DATE = DateTime.Now,
                                ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString()
                            };
                            model.CC_ATTACHMENTs.Add(attachment);
                        }
                    }
                }

                var CHANGE_PLAN_ID = _service.GetLastId("CC_CHANGE_PLAN", "CHANGE_PLAN_ID");
                var IdSum = _service.GetLastId("CC_CHANGE_PLAN_ACTION_SUMMARY", "ID");
                var ID = _service.GetLastId("CC_CHANGE_PLAN_FUNC_APPROVER", "ID");
                model.PLANNED_BY = userId;
                model.CHANGE_PLAN_DATE = DateTime.Now;

                if (model.CHANGE_PLAN_ID == 0)
                {
                    CHANGE_PLAN_ID = ++CHANGE_PLAN_ID;

                    model.CHANGE_PLAN_DATE = DateTime.Now;
                    model.PLANNED_BY = userId;
                    model.ENTERED_BY = userId;
                    model.ENTERED_DATE = DateTime.Now;
                    model.ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();

                    await _service.Add(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }

                else
                {
                    model.UPDATED_BY = userId;
                    model.UPDATED_DATE = DateTime.Now;
                    model.UPDATED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();

                    await _service.Update(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                result.Success = false;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        public async Task<string> PlanList([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetFilteredList(model);
        }
    }
}
