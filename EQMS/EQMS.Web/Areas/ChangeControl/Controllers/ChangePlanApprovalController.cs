using EQMS.Domain.Common;
using EQMS.Domain.Entities;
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
    public class ChangePlanApprovalController : Controller
    {

        private readonly IChangePlanApprovalService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        //private readonly string _folder = "attachments";

        public ChangePlanApprovalController(IChangePlanApprovalService service, ILogError logger, IWebHostEnvironment env)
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
        public async Task<string> GetFuncApprovalList()
        {
            return await _service.GetFuncApprovalList(User.GetUserId());
        }

        [HttpGet]
        public async Task<string> GetFunctionalApproval(string raiseCCNo)
        {
            return await _service.GetFunctionalApproval(raiseCCNo);
        }

        [HttpPost]
        public async Task<string> FilterPlanApprovalList([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.FilterPlanApprovalList(model);
        }

        [HttpPost]
        public async Task<Result<CC_CHANGE_PLAN_APPROVAL>> AddOrUpdate([FromBody] CC_CHANGE_PLAN_APPROVAL model)
        {

            if (!ModelState.IsValid)
            {
                var err = ModelState.ErrorCount;
            }
            var result = new Result<CC_CHANGE_PLAN_APPROVAL>();
            try
            {
                var userId = Convert.ToInt32(User.GetUserId());
                var CHANGE_PLAN_APPROVAL_ID = _service.GetLastId("CC_CHANGE_PLAN_APPROVAL ", "CHANGE_PLAN_APPROVAL_ID");
                if (model.CHANGE_PLAN_APPROVAL_ID == 0)
                {
                    CHANGE_PLAN_APPROVAL_ID = ++CHANGE_PLAN_APPROVAL_ID;
                    model.ENTERED_BY = userId;
                    model.CHANGE_PLAN_APPROVAL_DATE = DateTime.Now;
                    model.QUALITY_APPROVER_ID = userId;
                    model.ENTERED_DATE = DateTime.Now;
                    model.ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();
                    await _service.Add(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    model.CHANGE_PLAN_APPROVAL_DATE = DateTime.Now;
                    model.UPDATED_TERMINAL= HttpContext?.Connection?.RemoteIpAddress?.ToString();
                    model.UPDATED_BY = userId;
                    model.UPDATED_DATE = DateTime.Now;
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
    }
}
