using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Repository.Interface;
using EQMS.Repository.UnitOfWork;
using EQMS.Service.Interface.QMS;

namespace EQMS.Service.Implementation.QMS
{
    public class CapaStatusService : BaseService<CA_PA>, ICapaStatusService
    {
        private readonly ICommonServices _commonService;
        private readonly IUnitOfWork _unitOfWork;
        public CapaStatusService(IUnitOfWork unitOfWork, ICommonServices commonService)
            : base(unitOfWork, commonService)
        {
            _commonService = commonService;
            _unitOfWork = unitOfWork;
        }

        public async Task<string> GetComplaintList(string userId)
        {
            var query = @"SELECT A.COMPLAINT_NO, C.TITLE_OF_COMPLAINT
                FROM QUALITY_APROVAL A, COMPLAINT_INVESTIGATION B, CUSTOMER_COMPLAINT C
               WHERE     A.IS_SUBMIT = 'Y'
                     AND A.COMPLAINT_NO = B.COMPLAINT_NO
                     AND A.COMPLAINT_NO = C.COMPLAINT_NO
                     AND A.STATUS = 'Approved'
                     AND B.INVESTIGATED_BY = :param1
                     AND A.COMPLAINT_NO NOT IN (SELECT DISTINCT COMPLAINT_NO
                                                  FROM CAPA_STATUS_REVIEW
                                                 WHERE IS_SUBMIT = 'Y')
            ORDER BY C.COMPLAINT_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { userId })));
        }

        public async Task<string> GetCapaStatusReview(string complaintNo)
        {
            var query = @"SELECT ID,
                   COMPLAINT_NO,
                   IS_SUBMIT,
                   FN_EMPLOYEE_NAME(UPDATED_BY) UPDATED_BY_NAME,
                   TO_CHAR(UPDATED_DATE, 'DD/MM/YYYY') REVIEW_DATE
              FROM CAPA_STATUS_REVIEW
              WHERE COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { complaintNo })));
        }

        public async Task UpdateCapa(CAPA_STATUS_REVIEW model, List<CUSTOMER_COMPLAINT_ATTACHMENT> attachments)
        {
            if(model.ID == 0)
            {
                model.ID = GetLastId("CAPA_STATUS_REVIEW", "ID") + 1;
                _unitOfWork.Repository<CAPA_STATUS_REVIEW>().Add(model);
            }
            else
            {
                _unitOfWork.Repository<CAPA_STATUS_REVIEW>().Edit(model);
            }

            _unitOfWork.Repository<CA_PA>().UpdateRange(model.CapaList);
            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>().AddRange(attachments);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<string> Search(ReportParams model)
        {
            var query = @"SELECT DISTINCT A.COMPLAINT_NO,
                   TO_CHAR(A.COMPLAINT_DATE, 'DD/MM/YYYY') COMPLAINT_DATE,
                   A.TITLE_OF_COMPLAINT,
                   C.NATURE_OF_COMPLAINT_NAME,
                   B.SKU_NAME PRODUCT_NAME,
                   A.COMPLAINT_RECEIVE_FROM,
                   D.IS_SUBMIT,
                   COMPLAINT_RECEIVE_DATE,
                   PRODUCT_CODE,
                   BATCH_NO,
                   A.NATURE_OF_COMPLAINT_CODE,
                   MANUFACTURING_SITE_CODE,
                   COMPLAINT_DETAILS
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   CAPA_STATUS_REVIEW D
             WHERE     A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.PRODUCT_CODE = B.SKU_CODE
                   AND A.COMPLAINT_NO = D.COMPLAINT_NO
                   --AND D.IS_SUBMIT = 'Y'
                   AND D.UPDATED_BY = " + model.USER_ID;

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

            if(!string.IsNullOrWhiteSpace(model.SUBMIT_STATUS))
            {
                query += " AND D.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }


            query += " ORDER BY COMPLAINT_NO";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }
    }
}