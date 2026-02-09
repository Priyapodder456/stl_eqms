using EQMS.Service.Interface.QMS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EQMS.Web.Areas.QMS.Controllers
{
    [Area("QMS")]
    [Authorize]
    public class MasterController : Controller
    {
        public IMasterDataService _service;

        public MasterController(IMasterDataService service)
        {
            _service = service;
        }

        public async Task<string> GetBrands()
        {
            return await _service.GetBrands();
        }

        public async Task<string> GetProducts()
        {
            return await _service.GetProducts();
        }

        public async Task<string> GetProductsByBrandId(string id)
        {
            return await _service.GetProductByBrandId(id);
        }

        public async Task<string> GetComplainNature()
        {
            return await _service.GetComplainNature();
        }

        public async Task<string> GetNatureOfChange()
        {
            return await _service.GetNatureOfChange();
        }

        public async Task<string> GetManufacturingSites()
        {
            return await _service.GetManufacturingSites();
        }
    }
}