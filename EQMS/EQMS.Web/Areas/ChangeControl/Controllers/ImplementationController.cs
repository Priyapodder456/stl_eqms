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
    public class ImplementationController : Controller
    {
        private readonly IImplementationService _service;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "attachments";

        public ImplementationController(IImplementationService service, ILogError logger, IWebHostEnvironment env)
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
        public async Task<string> GetPlanApprovalList()
        {
            return await _service.GetPlanApprovalList(User.GetUserId());
        }

        [HttpGet]
        public async Task<string> GetPlanApproval(string raiseCCNo)
        {
            return await _service.GetPlanApproval(raiseCCNo);
        }

        [HttpGet]
        public async Task<string> GetImplementationStatusDetails(string raiseCCNo)
        {
            return await _service.GetImplementationStatusDetails(raiseCCNo);
        }

        //[HttpGet]
        //public async Task<string> GetImplementationStatus(string ccRaiseNo)
        //{
        //    return await _service.GetImplementationStatus(ccRaiseNo);
        //}

        [HttpPost]
        public async Task<string> FilterImplementationList([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _service.FilterImplementationList(model);
        }

        [HttpPost]
        public async Task<Result<CC_IMPLEMENTATION>> AddOrUpdate(CC_IMPLEMENTATION model, List<IFormFile> files)
        {
            if (!ModelState.IsValid)
            {
                var err = ModelState.ErrorCount;
            }
            var result = new Result<CC_IMPLEMENTATION>();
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
                                ATTACHMENT_FROM = "Implementation",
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
                var IMPLEMENTATION_ID = _service.GetLastId("CC_IMPLEMENTATION", "IMPLEMENTATION_ID");
                var IdImplementationStatus = _service.GetLastId("CC_IMPLEMENTATION_PLAN_STATUS", "ID");
                if (model.IMPLEMENTATION_ID == 0)
                {
                    IMPLEMENTATION_ID = ++IMPLEMENTATION_ID;

                    model.IMPLEMENTATION_DATE = DateTime.Now;
                    model.IMPLEMENTED_BY_ID =userId;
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
                    model.IMPLEMENTED_BY_ID = userId;
                    model.IMPLEMENTATION_DATE = DateTime.Now;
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
