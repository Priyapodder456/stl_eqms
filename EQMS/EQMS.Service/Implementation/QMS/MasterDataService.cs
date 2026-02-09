using EQMS.Repository.Interface;
using EQMS.Service.Interface.QMS;

namespace EQMS.Service.Implementation.QMS
{
    public class MasterDataService : IMasterDataService
    {
        private readonly ICommonServices _commonService;

        public MasterDataService(ICommonServices commonService)
        {
            _commonService = commonService;
        }

        public async Task<string> GetBrands()
        {
            var query = @"SELECT BRAND_ID, BRAND_CODE, BRAND_NAME FROM BRAND_INFO
                WHERE STATUS = 'Active'";
            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetProducts()
        {
            var query = @"SELECT SKU_CODE PRODUCT_CODE, SKU_NAME PRODUCT_NAME, PACK_SIZE
                FROM PRODUCT_INFO
            ORDER BY PRODUCT_CODE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetProductByBrandId(string id)
        {
            var query = @"SELECT SKU_CODE PRODUCT_CODE, SKU_NAME PRODUCT_NAME, PACK_SIZE
                FROM PRODUCT_INFO
                WHERE BRAND_ID = :param1 or :param1 = 0
                ORDER BY PRODUCT_CODE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { id })));
        }

        public async Task<string> GetComplainNature()
        {
            var query = @"SELECT NATURE_OF_COMPLAINT_CODE, NATURE_OF_COMPLAINT_NAME
                FROM NATURE_OF_COMPLAINT_INFO
            WHERE STATUS = 'Active'
            ORDER BY NATURE_OF_COMPLAINT_CODE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetNatureOfChange()
        {
            var query = @"SELECT ID, NAME
                        FROM NATURE_OF_CHANGE
                    ORDER BY ID";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetManufacturingSites()
        {
            var query = @"SELECT MANUFACTURING_SITE_CODE, MANUFACTURING_SITE_NAME
                FROM MANUFACTURING_SITE_INFO
            WHERE STATUS = 'Active'
            ORDER BY MANUFACTURING_SITE_CODE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }
    }
}