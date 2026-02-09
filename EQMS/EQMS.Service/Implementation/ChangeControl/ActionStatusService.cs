using EQMS.Domain.Common;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.ChangeControl;


namespace EQMS.Service.Implementation.ChangeControl
{
    public class ActionStatusService: IActionStatusService
    {
        private readonly ICommonServices _commonService;
        public ActionStatusService(ICommonServices commonService)
        {
            _commonService = commonService;
        }

        public async Task<string> GetActionStatus(ReportParams model)
        {
            var query = @"SELECT C.IMPLEMENTATION_ID,
                        A.CC_RAISE_NO,
                        A.CC_TITLE,
                        A.MANUFACTURING_SITE,
                        A.LOCATION_OF_CHANGE,
                        PRODUCT,
                        A.TYPE_OF_CHANGE,
                        TO_CHAR(B.UPDATED_DATE, 'DD/MM/YYYY') PLAN_DATE,
                        A.NATURE_OF_CHANGE,
                        A.DESCRIPTION_OF_THE_CHANGE,
                        A.JUSTIFICATION_OF_CHANGS,
                        A.MILESTONE,
                        B.ACTION,
                        TO_CHAR(B.TARGET_DATE, 'DD/MM/YYYY') TARGET_DATE,
                        NVL(C.STATUS, 'Pending') STATUS
                    FROM
                        CC_RAISE A,
                        CC_CHANGE_PLAN_ACTION_SUMMARY B,
                        CC_IMPLEMENTATION_PLAN_STATUS C,
                        CC_CHANGE_PLAN D
                    WHERE 
                    A.CC_RAISE_NO = B.CC_RAISE_NO
                    AND A.CC_RAISE_NO = D.CC_RAISE_NO
                    AND D.IS_SUBMIT = 'Y'
                    AND B.CC_RAISE_NO = C.CC_RAISE_NO(+)
                    AND B.RESPONSIBILITY = " + model.USER_ID;

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (B.ENTERED_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (B.ENTERED_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (!string.IsNullOrWhiteSpace(model.NATURE_OF_CHANGE))
            {
                query += " AND A.NATURE_OF_CHANGE = '" + model.NATURE_OF_CHANGE + "'";
            }
            //if (!string.IsNullOrWhiteSpace(model.SUBMIT_STATUS))
            //{
            //    query += " AND C.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            //}

            query += " ORDER BY CC_RAISE_NO";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }
    }
}
