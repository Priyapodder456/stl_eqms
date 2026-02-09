using EQMS.Domain.Common;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.ChangeControl;

namespace EQMS.Service.Implementation.ChangeControl
{
    public class ChangeControlStatusService : IChangeControlStatusService
    {
        private readonly ICommonServices _commonService;
        public ChangeControlStatusService(ICommonServices commonService)
        {
            _commonService = commonService;
        }

        public async Task<string> GetCCRecords()
        {
            var query = @"SELECT CC_RAISE_ID, CC_RAISE_NO, CC_TITLE FROM CC_RAISE";

            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> Search(ReportParams model)
        {
            var query = @"SELECT CC_RAISE_ID,
                   CC_RAISE_NO,
                   TO_CHAR(CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE,
                   CC_TITLE,
                   MANUFACTURING_SITE,
                   LOCATION_OF_CHANGE,
                   PRODUCT,
                   TYPE_OF_CHANGE,
                   NATURE_OF_CHANGE,
                   DESCRIPTION_OF_THE_CHANGE,
                   JUSTIFICATION_OF_CHANGS,
                   MILESTONE,
                   REVIEWER_ID,
                   RISER_ID,
                   IS_SUBMIT,
                   FN_CC_STATUS(CC_RAISE_NO) STATUS
              FROM CC_RAISE A WHERE 1=1";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (A.CC_RAISE_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (A.CC_RAISE_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            //if (model.BRAND_ID != null && model.BRAND_ID != 0)
            //{
            //    query += " AND B.BRAND_ID = '" + model.BRAND_ID + "'";
            //}

            //if (!string.IsNullOrWhiteSpace(model.PRODUCT_CODE))
            //{
            //    query += " AND A.PRODUCT_CODE = '" + model.PRODUCT_CODE + "'";
            //}

            if (!string.IsNullOrWhiteSpace(model.NATURE_OF_CHANGE))
            {
                query += " AND A.NATURE_OF_CHANGE = '" + model.NATURE_OF_CHANGE + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.CC_RAISE_NO))
            {
                query += " AND A.CC_RAISE_NO = '" + model.CC_RAISE_NO + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.MANUFACTURING_SITE))
            {
                query += " AND A.MANUFACTURING_SITE = '" + model.MANUFACTURING_SITE + "'";
            }

            query += " ORDER BY A.CC_RAISE_NO";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }
    }
}
