using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Service.Interface.QMS;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;

namespace EQMS.Web.Areas.ChangeControl.Controllers
{
    [Area("ChangeControl")]
    [Authorize]
    public class ImpactAssessmentController : Controller
    {
        private readonly IImpactAssessmentService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        //private readonly string _folder = "attachments";

        public ImpactAssessmentController(IImpactAssessmentService service, ILogError logger, IWebHostEnvironment env)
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
        public async Task<string> GetRaiseCCList()
        {
            return await _service.GetRaiseCCList(User.GetUserId());
        }

        [HttpGet]
        public async Task<string> GetImpactAssessment(string ccRaiseNo)
        {
            return await _service.GetImpactAssessment(ccRaiseNo);
        }

        [HttpGet]
        public async Task<string> GetImpactAssessmentByUserId(string ccRaiseNo)
        {
            return await _service.GetImpactAssessmentByUserId(ccRaiseNo, User.GetUserId());
        }

        [HttpPost]
        public async Task<string> FilterAssessment([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.FilterAssessment(model);
        }

        [HttpPost]
        public async Task<Result<CC_IMPACT_ASSESSMENT>> AddOrUpdate([FromBody] CC_IMPACT_ASSESSMENT model)
        {

            if (!ModelState.IsValid)
            {
                var err = ModelState.ErrorCount;
            }
            var result = new Result<CC_IMPACT_ASSESSMENT>();
            try
            {
                var userId = Convert.ToInt32(User.GetUserId());
                model.ASSESSMENT_BY = userId;
                if (model.IMPACT_ASSESSMENT_ID == 0)
                {
                    model.ENTERED_BY = userId;
                    model.UPDATED_DATE = DateTime.Now;
                    model.ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();
                    model.UPDATED_BY = userId;

                    //model.REVIEWER
                    model.UPDATED_DATE = DateTime.Now;
                    await _service.Add(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;

                }
                else
                {
                    model.UPDATED_DATE = DateTime.Now;
                    model.UPDATED_BY = userId;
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
