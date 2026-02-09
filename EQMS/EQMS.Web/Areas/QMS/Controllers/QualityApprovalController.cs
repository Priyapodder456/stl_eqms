using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Service.Interface.QMS;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EQMS.Web.Areas.QMS.Controllers
{
    [Area("QMS")]
    [Authorize]
    public class QualityApprovalController : Controller
    {
        public readonly IQualityApprovalService _service;
        public readonly ILogError _logger;
        public readonly IInvestigationService _investigationService;

        public QualityApprovalController(IQualityApprovalService service, ILogError logger, IInvestigationService investigationService)
        {
            _service = service;
            _logger = logger;
            _investigationService = investigationService;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<string> GetComplaintList()
        {
            return await _service.GetComplaintList(User.GetUserId());
        }

        [HttpGet]
        public async Task<string> GetQualityApproval(string complaintNo)
        {
            return await _service.GetQualityApproval(complaintNo);
        }

        [HttpPost]
        public async Task<string> GetList([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetList(model);
        }

        [HttpPost]
        public async Task<Result<QUALITY_APROVAL>> AddOrUpdate([FromBody] QUALITY_APROVAL model)
        {
            var result = new Result<QUALITY_APROVAL>();
            try
            {
                if (model.ID == 0)
                {
                    model.ENTRY_DATE = DateTime.Now;
                    model.ID = _service.GetLastId("QUALITY_APROVAL", "ID") + 1;
                    model.REVIEWED_BY = Convert.ToInt32(User.GetUserId());
                    await _service.InsertAsync(model);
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

                    //if send for further investigation,
                    //then make the investigation submission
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
    }
}