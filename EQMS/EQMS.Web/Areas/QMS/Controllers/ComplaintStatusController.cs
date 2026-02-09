using EQMS.Domain.Common;
using EQMS.Service.Interface.QMS;
using EQMS.Utility;
using EQMS.Web.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EQMS.Web.Areas.QMS.Controllers
{
    [Area("QMS")]
    [Authorize]
    public class ComplaintStatusController : Controller
    {
        private readonly IComplaintStatusService _service;
        private readonly ILogError _logger;

        public ComplaintStatusController(IComplaintStatusService service, ILogError logger)
        {
            _service = service;
            _logger = logger;
        }

        [AuthorizeCheck]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<string> GetComplaintNumbers()
        {
            return await _service.GetComplaintNumbers();
        }

        public async Task<string> GetManufacturingSites()
        {
            return await _service.GetManufacturingSites();
        }

        public async Task<string> GetComplaints([FromBody] ReportParams model)
        {
            return await _service.GetComplaints(model);
        }

        public async Task<string> GetFunctionalApprover(string complaintNo)
        {
            return await _service.GetFunctionalApprover(complaintNo);
        }

        public async Task<string> GetQualityApprover(string complaintNo)
        {
            return await _service.GetQualityApprover(complaintNo);
        }
    }
}