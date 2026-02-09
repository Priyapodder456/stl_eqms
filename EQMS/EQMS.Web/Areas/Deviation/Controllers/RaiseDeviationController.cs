using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Hubs;
using EQMS.Service.Interface.Deviation;
using EQMS.Utility;
using EQMS.Utility.Static;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Web.Areas.Deviation.Controllers
{
    [Authorize]
    [Area("Deviation")]
    public class RaiseDeviationController : Controller
    {
        private readonly ILogError _logger;
        private readonly IWebHostEnvironment _env;
        private readonly string _folder = "dv_attachments";
        private IRaiseDeviationService _raiseDevService;
        private readonly IHubContext<NotificationHub> _notificationHub;

        public RaiseDeviationController(ILogError logger, IRaiseDeviationService raiseDevService,
        IWebHostEnvironment env, IHubContext<NotificationHub> notificationHub)
        {
            _raiseDevService = raiseDevService;
            //_service = service;
            _logger = logger;
            _env = env;
            _notificationHub = notificationHub;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<string> GetReviewData(string deviationNo)
        {
            return await _raiseDevService.GetReviewData(deviationNo);
        }

        [HttpGet]
        public async Task<string> GetFactory()
        {
            return await _raiseDevService.GetFactory();
        }

        [HttpGet]
        public async Task<string> GetDeviation()
        {
            return await _raiseDevService.GetDeviation();
        }

        [HttpGet]
        public async Task<string> GetProduct()
        {
            return await _raiseDevService.GetProduct();
        }

        [HttpGet]
        public async Task<string> GetManufacture()
        {
            return await _raiseDevService.GetManufacture();
        }

        [HttpGet]
        public async Task<string> GetRaiseDv(string raiseDVNo)
        {
            return await _raiseDevService.GetRaiseDv(raiseDVNo);
        }

        [HttpGet]
        public async Task<string> GetDepartmentVw(string RAISE_BY)
        {
            RAISE_BY = User.GetUserId();
            return await _raiseDevService.GetDepartmentVw(RAISE_BY);
        }

        [HttpGet]
        public async Task<string> GetDeviationAreaList()
        {
            return await _raiseDevService.GetDeviationAreaList();
        }

        [HttpGet]
        public async Task<string> GetMeasurementUnit()
        {
            return await _raiseDevService.GetMeasurementUnit();
        }

        [HttpGet]
        public async Task<IEnumerable<DV_ATTACHMENT>> GetAttachment(string deviationNo)
        {
            return await _raiseDevService.Get()
                .Where(e => e.DEVIATION_NO == deviationNo)
                .Select(e => e.DV_ATTACHMENTs)
                .FirstOrDefaultAsync();
        }

        public async Task<Result> DeleteAttachment([FromBody] DV_ATTACHMENT model)
        {
            var result = new Result();
            try
            {
                FileManager.DeleteFile(Path.Combine(_env.WebRootPath, model.ATTACHMENT_LINK[1..]));
                await _raiseDevService.DeleteAttachment(model.ATTACHMENT_ID);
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

        [HttpPost]
        public async Task<Result<DV_RAISE>> AddOrUpdate(DV_RAISE model, List<IFormFile> files)
        {
            var result = new Result<DV_RAISE>();
            try
            {
                if (model == null)
                {
                    result.Success = false;
                    result.Message = "Model is null";
                    return result;
                }

                model.ATTACHMENTs = new List<DV_ATTACHMENT>();
                var userId = Convert.ToInt32(User.GetUserId());
                var employeeName = User.GetEmployeeName();

                if (model.ID == 0)
                {
                    model.DEVIATION_NO = await _raiseDevService.GetDVRaiseNo();
                }

                if (files != null)
                {
                    var attachmentId = _raiseDevService.GetLastId("DV_ATTACHMENT", "ATTACHMENT_ID");
                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            var filename = await FileManager.UploadFile(Path.Combine(_env.WebRootPath, _folder), file);
                            if (string.IsNullOrWhiteSpace(filename))
                            {
                                result.Success = false;
                                result.Message = "Invalid file type";
                                return result;
                            }
                            var attachment = new DV_ATTACHMENT
                            {
                                ATTACHMENT_ID = ++attachmentId,
                                ATTACHMENT_DATE = DateTime.Now,
                                ATTACHMENT_NAME = file.FileName,
                                ATTACHMENT_LINK = Path.Combine("\\", _folder, filename),
                                ATTACHMENT_FROM = "DVRAISE",
                                DEVIATION_NO = model.DEVIATION_NO,
                                USER_ID = userId,
                                ENTERED_BY = int.Parse(User.GetUserId()),
                                ENTERED_DATE = DateTime.Now,
                                ENTERED_TERMINAL = HttpContext?.Connection?.RemoteIpAddress?.ToString()
                            };
                            model.ATTACHMENTs.Add(attachment);
                        }
                    }
                }

                model.RAISE_BY = Convert.ToInt32(User.GetUserId());
                model.RAISED_DATE = DateTime.Now;

                if (model.ID == 0)
                {
                    await _raiseDevService.Add(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_CREATED;
                }
                else
                {
                    var notificationUser = await _raiseDevService.Update(model);
                    result.Message = ResponseMessage.SUCCESSFULLY_UPDATED;
                    if (model.IS_SUBMIT == "Y")
                    {
                        result.Message = ResponseMessage.SUCCESSFULLY_SUBMITTED;

                        if (notificationUser != null && notificationUser.Count > 0)
                        {
                            await _notificationHub.Clients.All.SendAsync("ReceiveMessageHandler", notificationUser, "New Notification came");
                        }
                    }
                }
                result.Data = model;
                result.Success = true;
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
        public async Task<string> GetDVRaises([FromBody] ReportParams model)
        {
            model.USER_ID = User.GetUserId();
            return await _raiseDevService.GetDVRaises(model);
        }
    }
}