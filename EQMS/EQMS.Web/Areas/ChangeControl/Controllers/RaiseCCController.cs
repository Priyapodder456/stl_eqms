using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Web.Areas.ChangeControl.Controllers
{
    [Area("ChangeControl")]
    [Authorize]
    public class RaiseCCController : Controller
    {
        private readonly IRaiseCCService _raiseCCService;
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "cc_attachments";

        public RaiseCCController(ILogError logger, IRaiseCCService raiseCCService,
            IWebHostEnvironment env)
        {
            _raiseCCService = raiseCCService;
            //_service = service;
            _logger = logger;
            _env = env;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<string> TypeOfChangeList()
        {
            return await _raiseCCService.TypeOfChangeList();
        }

        [HttpGet]
        public async Task<string> LocationOfChangeList()
        {
            return await _raiseCCService.LocationOfChangeList();
        }

        [HttpGet]
        public async Task<string> GetNatureOfChange()
        {
            return await _raiseCCService.GetNatureOfChange();
        }

        [HttpGet]
        public async Task<string> GetRaiseCC(string raiseCCNo)
        {
            return await _raiseCCService.GetRaiseCC(raiseCCNo);
        }

        [HttpGet]
        public async Task<IEnumerable<CC_ATTACHMENT>> GetAttachment(string raiseNO)
        {
            return await _raiseCCService.Get()
                .Where(e => e.CC_RAISE_NO == raiseNO)
                .Select(e => e.CC_ATTACHMENTs)
                .FirstOrDefaultAsync();
        }

        [HttpPost]
        public async Task<Result<CC_RAISE>> AddOrUpdate(CC_RAISE model, List<IFormFile> files)
        {
            var result = new Result<CC_RAISE>();
            var userId = Convert.ToInt32(User.GetUserId());

            try
            {
                if (files != null)
                {
                    var attachmentId = _raiseCCService.GetLastId("CC_ATTACHMENT", "ATTACHMENT_ID");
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
                                ATTACHMENT_FROM = "Raise",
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

                if (model?.CC_RAISE_ID == 0)
                {
                    // If CC_RAISE_ID is 0, it's a new entry, so you want to add it.
                    var lastRaiseId = _raiseCCService.GetLastId("CC_RAISE", "CC_RAISE_ID");
                    var newRaiseId = lastRaiseId + 1;
                    model.CC_RAISE_ID = newRaiseId;
                    model.RISER_ID = userId;

                    model.ENTERED_BY = userId;
                    model.ENTERED_DATE = DateTime.Now;
                    model.ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString();

                    await _raiseCCService.Add(model);
                    result.Data = model;
                    result.Success = true;
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    // If CC_RAISE_ID is not 0, it's an existing entry, so you want to update it.
                    model.UPDATED_BY = userId;
                    await _raiseCCService.Update(model);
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
        public async Task<string> GetCCRaises([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _raiseCCService.GetCCRaises(model);
        }

        [HttpPost]
        public async Task<Result> DeleteAttachment([FromBody] CC_ATTACHMENT model)
        {
            var result = new Result();
            try
            {
                FileManager.DeleteFile(Path.Combine(_env.WebRootPath, model.ATTACHMENT_LINK[1..]));
                await _raiseCCService.DeleteAttachment(model.ATTACHMENT_ID);
                result.Success = true;
                result.Message = ResponseMessage.SUCCESSFULLY_DELETED;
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