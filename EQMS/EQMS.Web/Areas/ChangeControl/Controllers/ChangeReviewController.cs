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
    public class ChangeReviewController : Controller
    {
        private readonly IChangeReviewService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        //private readonly string _folder = "attachments";

        public ChangeReviewController(IChangeReviewService service, ILogError logger, IWebHostEnvironment env)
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
        public async Task<string> GetCCRaiseList()
        {
            return await _service.GetCCRaiseList(User.GetUserId());
        }

        [HttpGet]
        public async Task<string> GetCCReview(string ccRaiseNo)
        {
            return await _service.GetCCReview(ccRaiseNo);
        }

        [HttpGet]
        public async Task<string> GetAccessor(string ccRaiseNo)
        {
            return await _service.GetAccessor(ccRaiseNo);
        }

        [HttpPost]
        public async Task<Result<CC_REVIEW>> AddOrUpdate([FromBody] CC_REVIEW model)
        {

            if (!ModelState.IsValid)
            {
                var err = ModelState.ErrorCount;
            }
            var result = new Result<CC_REVIEW>();
            try
            {
                var userId = Convert.ToInt32(User.GetUserId());
                model.REVIEWER_ID = userId;
                model.REVIEW_DATE = DateTime.Now;

                if (model.REVIEW_ID == 0)
                {
                    model.ENTERED_BY = userId;
                    model.ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();
                    model.ENTERED_DATE = DateTime.Now;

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
        public async Task<string> ReviewList([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.GetReviewList(model);
        }
    }
}
