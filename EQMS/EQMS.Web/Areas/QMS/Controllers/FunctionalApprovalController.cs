using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Service.Interface.QMS;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Web.Areas.QMS.Controllers
{
    [Area("QMS")]
    [Authorize]
    public class FunctionalApprovalController : Controller
    {
        public readonly IFunctionalApprovalService _service;
        public readonly ILogError _logger;

        public FunctionalApprovalController(IFunctionalApprovalService service,
            ILogError log)
        {
            _service = service;
            _logger = log;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<string> GetComplaintsForApproval()
        {
            return await _service.GetComplaintsForApproval(User.GetUserId());
        }

        public async Task<string> GetFunctionalApproval(string complaintNo)
        {
            return await _service.GetFunctionalApproval(complaintNo);
        }

        public async Task<string> GetLastFunctionalApproval(string complaintNo)
        {
            return await _service.GetLastFunctionalApproval(complaintNo);
        }

        [HttpPost]
        public async Task<Result<FUNCTIONAL_APPROVAL>> FunctionalApproval([FromBody] FUNCTIONAL_APPROVAL model)
        {
            var result = new Result<FUNCTIONAL_APPROVAL>();

            //if (!ModelState.IsValid)
            //{
            //    var err = ModelState.ErrorCount;
            //}

            try
            {
                if (model.ID == 0)
                {
                    model.ENTRY_DATE = DateTime.Now;
                    model.ID = _service.GetLastId("FUNCTIONAL_APPROVAL", "ID") + 1;
                    model.REVIEWED_BY = Convert.ToInt32(User.GetUserId());
                    await _service.Add(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    model.ENTRY_DATE = await _service.Get().Where(e => e.ID == model.ID)
                        .Select(e => e.ENTRY_DATE)
                        .FirstOrDefaultAsync();
                    model.REVIEWED_BY = Convert.ToInt32(User.GetUserId());
                    await _service.Update(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
                }
            }
            catch (Exception exp)
            {
                _logger.Error(exp);
                result.Success = false;
                result.Message = ResponseMessage.SERVER_ERROR;
            }
            return result;
        }

        [HttpPost]
        public async Task<string> GetApprovalList([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetApprovalList(model);
        }
    }
}