using EQMS.Domain.Common;
using EQMS.Repository.Interface;
using EQMS.Service.Interface.Deviation;
using EQMS.Utility;

namespace EQMS.Service.Implementation.Deviation
{
    public class DeviationStatusService : IDeviationStatusService
    {
        private readonly ICommonServices _commonService;
        private readonly ILogError _logger;

        public DeviationStatusService(ICommonServices commonServices, ILogError logError)
        {
            _commonService = commonServices;
            _logger = logError;
        }

        public async Task<string> GetDeviationAreas()
        {
            var query = @"SELECT DISTINCT DEVIATION_AREA FROM DV_RAISE";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> DeviationNumbers()
        {
            var query = @"SELECT DEVIATION_NO,TITLE_OF_DEVIATION FROM DV_RAISE";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetLocations()
        {
            var query = @"SELECT LOCATION FROM DV_RAISE";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetMarket()
        {
            var query = @"SELECT MARKET FROM DV_RAISE";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetDeviations(ReportParams model)
        {
            var query = @"SELECT ID,
                     DEVIATION_NO,
                     TITLE_OF_DEVIATION,
                     CLASSIFICATION,
                     TO_CHAR(OCCURRENCE_DATE, 'DD/MM/YYYY') OCCURRENCE_DATE,
                     TO_CHAR(RAISED_DATE, 'DD/MM/YYYY') RAISED_DATE,
                     DEVIATION_TYPE,
                     FACTORY,
                     DEPARTMENT,
                     FN_DEVIATION_STATUS(DEVIATION_NO) DEVIATION_STATUS
                FROM DV_RAISE
               WHERE 1 = 1";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (OCCURRENCE_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (OCCURRENCE_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (!string.IsNullOrWhiteSpace(model.CLASSIFICATION))
            {
                query += " AND CLASSIFICATION = '" + model.CLASSIFICATION + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.DEVIATION_NO))
            {
                query += " AND DEVIATION_NO = '" + model.DEVIATION_NO + "'";
            }

            query += " ORDER BY DEVIATION_NO DESC";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }
        public async Task<string> GetCAPADeviationList(ReportParams model)
        {
            var query = @"SELECT DISTINCT a.ID,
                   a.DEVIATION_NO,
                   a.TITLE_OF_DEVIATION,
                   a.CLASSIFICATION,
                   TO_CHAR (a.OCCURRENCE_DATE, 'DD/MM/YYYY') OCCURRENCE_DATE,
                   TO_CHAR (a.RAISED_DATE, 'DD/MM/YYYY') RAISED_DATE,
                   a.DEVIATION_TYPE,
                   a.FACTORY,
                   a.DEPARTMENT,
                   FN_DEVIATION_STATUS (a.DEVIATION_NO) DEVIATION_STATUS
              FROM DV_RAISE a, DV_CAPA_PLAN b
             WHERE a.DEVIATION_NO = b.DEVIATION_NO
             AND b.RESPONSIBILITY = :param1";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (OCCURRENCE_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (OCCURRENCE_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (!string.IsNullOrWhiteSpace(model.CLASSIFICATION))
            {
                query += " AND CLASSIFICATION = '" + model.CLASSIFICATION + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.DEVIATION_NO))
            {
                query += " AND DEVIATION_NO = '" + model.DEVIATION_NO + "'";
            }

            query += " ORDER BY DEVIATION_NO DESC";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { model.USER_ID })));
        }

        public async Task<string> GetFunctionalApprover(string deviationNo)
        {
            var query = @"SELECT A.DEVIATION_NO,
                   A.APPROVER_ID,
                   A.INVESTIGATION_ID,
                   B.EMPLOYEE_NAME,
                   B.DESIGNATION,
                   B.DEPARTMENT
              FROM DV_FUNCTIONAL_APPROVER A, USER_INFO B
             WHERE A.APPROVER_ID = B.USER_ID
             AND A.DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }

        public async Task<string> GetQualityApprover(string deviationNo)
        {
            var query = @"SELECT A.DEVIATION_NO,
                   A.APPROVER_ID,
                   A.INVESTIGATION_ID,
                   B.EMPLOYEE_NAME,
                   B.DESIGNATION,
                   B.DEPARTMENT
              FROM DV_FUNCTIONAL_APPROVER A, USER_INFO B
             WHERE A.APPROVER_ID = B.USER_ID
             AND A.DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }
    }
}