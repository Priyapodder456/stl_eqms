using EQMS.Domain.Common;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.QMS;
using EQMS.Utility;

namespace EQMS.Service.Implementation.QMS
{
    public class ComplaintStatusService : IComplaintStatusService
    {
        private readonly ICommonServices _commonService;
        private readonly ILogError _logger;

        public ComplaintStatusService(ICommonServices commonServices, ILogError logError)
        {
            _commonService = commonServices;
            _logger = logError;
        }

        public async Task<string> GetComplaintNumbers()
        {
            var query = @"SELECT COMPLAINT_NO, TITLE_OF_COMPLAINT FROM CUSTOMER_COMPLAINT";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetManufacturingSites()
        {
            var query = @"SELECT MANUFACTURING_SITE_CODE, MANUFACTURING_SITE_NAME FROM MANUFACTURING_SITE_INFO";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetComplaints(ReportParams model)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                   A.COMPLAINT_DATE,
                   A.TITLE_OF_COMPLAINT,
                   C.NATURE_OF_COMPLAINT_NAME,
                   B.SKU_NAME PRODUCT_NAME,
                   A.COMPLAINT_RECEIVE_FROM,
                   D.MANUFACTURING_SITE_NAME MANUFACTURING_SITE,
                   FN_COMPLAINT_STATUS(A.COMPLAINT_NO) COMPLAINT_STATUS
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   MANUFACTURING_SITE_INFO D
             WHERE     A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.PRODUCT_CODE = B.SKU_CODE(+)
                   AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (A.COMPLAINT_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (A.COMPLAINT_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.BRAND_ID != null && model.BRAND_ID != 0)
            {
                query += " AND B.BRAND_ID = '" + model.BRAND_ID + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.PRODUCT_CODE))
            {
                query += " AND A.PRODUCT_CODE = '" + model.PRODUCT_CODE + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.NATURE_OF_COMPLAINT_CODE))
            {
                query += " AND A.NATURE_OF_COMPLAINT_CODE = '" + model.NATURE_OF_COMPLAINT_CODE + "'";
            }

            if(!string.IsNullOrWhiteSpace(model.COMPLAINT_NO))
            {
                query += " AND A.COMPLAINT_NO = '" + model.COMPLAINT_NO + "'";
            }

            if(!string.IsNullOrWhiteSpace(model.MANUFACTURING_SITE_CODE))
            {
                query += " AND A.MANUFACTURING_SITE_CODE = '" + model.MANUFACTURING_SITE_CODE + "'";
            }

            query += " ORDER BY COMPLAINT_NO";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetFunctionalApprover(string complaintNo)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                   A.INVESTIGATION_ID,
                   A.USER_ID,
                   A.ENTRY_DATE,
                   A.REVIEWER_TYPE,
                   B.EMPLOYEE_NAME,
                   B.DESIGNATION,
                   B.DEPARTMENT
              FROM FUNCTIONAL_APPROVER A, USER_INFO B
             WHERE A.USER_ID = B.USER_ID
             AND A.COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { complaintNo })));
        }

        public async Task<string> GetQualityApprover(string complaintNo)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                   A.USER_ID,
                   A.ENTRY_DATE,
                   A.REVIEWER_TYPE,
                   B.EMPLOYEE_NAME,
                   B.DESIGNATION,
                   B.DEPARTMENT
              FROM QUALITY_APPROVER A, USER_INFO B
             WHERE A.USER_ID = B.USER_ID
             AND A.COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { complaintNo })));
        }
    }
}