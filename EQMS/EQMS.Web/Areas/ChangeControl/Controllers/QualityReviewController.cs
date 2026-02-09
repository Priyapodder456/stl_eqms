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
    public class QualityReviewController : Controller
    {
        private readonly IQualityReviewerService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        //private readonly string _folder = "attachments";

        public QualityReviewController(IQualityReviewerService service, ILogError logger, IWebHostEnvironment env)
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
        public async Task<string> GetImplementationRaiseList()
        {
            return await _service.GetImplementationRaiseList(User.GetUserId());
        }

        [HttpGet]
        public async Task<string> GetQualityReviewData(string raiseCCNo)
        {
            return await _service.GetQualityReviewData(raiseCCNo);
        }

        [HttpGet]
        public async Task<string> GetImplementationData(string raiseCCNo)
        {
            return await _service.GetImplementationData(raiseCCNo);
        }

        [HttpPost]
        public async Task<string> FilterQualityReviewList([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.FilterQualityReviewList(model);
        }

        [HttpPost]
        public async Task<Result<CC_QUALITY_FINAL_APPROVAL>> AddOrUpdate([FromBody] CC_QUALITY_FINAL_APPROVAL model)
        {

            if (!ModelState.IsValid)
            {
                var err = ModelState.ErrorCount;
            }
            var result = new Result<CC_QUALITY_FINAL_APPROVAL>();
            try
            {
                var userId = Convert.ToInt32(User.GetUserId());
                if (model.IS_SUBMIT == "Y")
                    model.QUALITY_FINAL_APPROVAL_DATE = DateTime.Now;

                if (model.QUALITY_FINAL_APPROVAL_ID == 0)
                {

                    model.ENTERED_BY = userId;
                    model.QUALITY_FINAL_APPROVAL_DATE = DateTime.Now;
                    model.REVIEWER_ID = userId;
                    model.ENTERED_DATE = DateTime.Now;
                    model.ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();
                    await _service.Add(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    model.QUALITY_FINAL_APPROVAL_DATE = DateTime.Now;
                    model.REVIEWER_ID= userId;
                    /*model.QUALITY_APPROVAL_DATE = DateTime.Now;
                    model.UPDATED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();*/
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
