using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels.Deviation;
using EQMS.Repository.Interface;
using EQMS.Repository.UnitOfWork;
using EQMS.Service.Interface;
using EQMS.Service.Interface.Deviation;
using EQMS.Service.Interface.Security;
using EQMS.Utility;
using EQMS.Utility.Static;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Service.Implementation.Deviation
{
    public class RaiseDeviationService : BaseService<DV_RAISE>, IRaiseDeviationService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;
        private readonly INotificationConfigurationService _notificationConfigureService;

        public RaiseDeviationService(IUnitOfWork unitOfWork, ICommonServices commonService,
            IEmailService emailService, IBaseService<USER_INFO> userService,
            INotificationService notificationService, ILogError logger, INotificationConfigurationService notificationConfigurationService) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
            _notificationConfigureService = notificationConfigurationService;
        }

        public async Task Add(DV_RAISE model)
        {
            var crId = GetLastId("DV_RAISE", "ID");
            model.ID = ++crId;

            if (model.ATTACHMENTs.Count > 0)
                _unitOfWork.Repository<DV_ATTACHMENT>().AddRange(model.ATTACHMENTs.ToList());

            _unitOfWork.Repository<DV_RAISE>().Add(model);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ICollection<string>> Update(DV_RAISE model)
        {
            var oldData = await _unitOfWork.Repository<DV_RAISE>()
            .Get(e => e.ID == model.ID)
            .AsNoTracking()
            .FirstOrDefaultAsync() ?? throw new Exception("Not Found!");

            model.RAISED_DATE = oldData.RAISED_DATE;

            if (model.ATTACHMENTs.Count > 0)
            {
                _unitOfWork.Repository<DV_ATTACHMENT>().AddRange(model.ATTACHMENTs.ToList());
            }

            _unitOfWork.Repository<DV_RAISE>().Edit(model);

            await _unitOfWork.SaveChangesAsync();

            if (model.IS_SUBMIT == "Y")
            {
                return await SendMailAndNotification(model);
            }

            return null;
        }

        public Task<string> GetDVRaiseNo()
        {
            return Task.FromResult(_commonService.GetMaximumNumber<string>("SELECT FN_GENERATE_DEVIATION_NO FROM DUAL"));
        }

        public async Task<string> GetReviewData(string deviationNo)
        {
            var query = @"SELECT ID,
                            DEVIATION_NO,
                            FN_EMPLOYEE_NAME(RAISE_BY) RAISE_BY,
                            TITLE_OF_DEVIATION,
                            CLASSIFICATION,
                            DESCRIPTION,
                            TO_CHAR(OCCURRENCE_DATE, 'DD/MM/YYYY') OCCURRENCE_DATE_VW,
                            TO_CHAR(RAISED_DATE, 'DD/MM/YYYY') RAISED_DATE,
                            DEVIATION_TYPE,
                            FACTORY,
                            DEPARTMENT,
                            CONTRACT_MANUFACTURER,
                            SUPPLIER,
                            PRODUCT_CODE,
                            QUANTITY,
                            BATCH_NO,
                            TO_CHAR(MFG_DATE, 'DD/MM/YYYY') MFG_DATE_VW,
                            TO_CHAR(RAISED_DATE, 'DD/MM/YYYY') ENTRY_DATE_VW,
                            TO_CHAR(EXP_DATE, 'DD/MM/YYYY') EXP_DATE_VW,
                            MANUFACTURED_BY,
                            B.MANUFACTURING_SITE_NAME MANUFACTURING_SITE_NAME,
                            UNIT,
                            IMMEDIATE_ACTION,
                            IS_SUBMIT,
                            FN_EMPLOYEE_NAME(ASSIGNED_TO) ASSIGNED_NAME,
                            ASSIGNED_TO
                        FROM DV_RAISE A, MANUFACTURING_SITE_INFO B
                    WHERE A.MANUFACTURED_BY = B.MANUFACTURING_SITE_CODE
                        AND DEVIATION_NO = :param1";

            var dt = (await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));

            return _commonService.DataTableToJSON(dt);
        }

        public async Task<string> GetFactory()
        {
            var query = @"SELECT ID, NAME
                            FROM DV_DEVIATION_AREA";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { })));
        }

        public async Task<string> GetProduct()
        {
            var query = @"SELECT PRODUCT_CODE, PRODUCT_NAME, PACK_SIZE
                            FROM VW_PRODUCT_INFO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { })));
        }

        public async Task<string> GetDeviation()
        {
            var query = @"SELECT ID, NAME
                            FROM DV_DEVIATION_TYPE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { })));
        }

        public async Task<string> GetManufacture()
        {
            var query = @"SELECT MANUFACTURING_SITE_CODE, MANUFACTURING_SITE_NAME
                            FROM MANUFACTURING_SITE_INFO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { })));
        }

        public async Task<string> GetRaiseDv(string raiseDVNo)
        {
            var query = @"SELECT ID,
            DEVIATION_NO,
            FN_EMPLOYEE_NAME(RAISE_BY) RAISE_BY,
            TITLE_OF_DEVIATION,
            FACTORY,
            DEPARTMENT,
            CLASSIFICATION,
            DESCRIPTION,
            TO_CHAR(OCCURRENCE_DATE, 'DD/MM/YYYY')OCCURRENCE_DATE,
            FN_EMPLOYEE_NAME(RAISE_BY) RAISE_BY,
            IS_SUBMIT
                FROM DV_RAISE
                WHERE DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseDVNo })));
        }

        public async Task<string> GetDepartmentVw(string RAISE_BY)
        {
            var query = @"SELECT DEPARTMENT AS DEPARTMENT_VW,FN_EMPLOYEE_NAME(USER_ID) RAISE_BY
                FROM USER_INFO
                WHERE USER_ID = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { RAISE_BY })));
        }

        public async Task<string> GetDeviationAreaList()
        {
            var query = @"SELECT DISTINCT NAME
                            FROM DV_DEVIATION_AREA
                            WHERE NAME IS NOT NULL";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { })));
        }

        public async Task<string> GetMeasurementUnit()
        {
            var query = @"SELECT * from MEASUREMENT_UNIT";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { })));
        }

        public async Task<ICollection<string>> SendMailAndNotification(DV_RAISE model)
        {
            var emails = await _notificationConfigureService.GetEmails(47);

            var query = @"SELECT A.DEVIATION_NO, A.TITLE_OF_DEVIATION,A.ASSIGNED_TO,B.EMAIL
                        FROM DV_RAISE A
                        JOIN USER_INFO B ON A.ASSIGNED_TO=B.USER_ID 
                        WHERE DEVIATION_NO = :param1";

            var data = (await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
                .ToList<DeviationVM>()
                .FirstOrDefault();

            // Combine emails
            var allEmails = string.IsNullOrEmpty(emails)
                ? data.EMAIL
                : $"{emails};{data.EMAIL}";


            if (!string.IsNullOrEmpty(allEmails))
            {
                EmailConfiguration email = new EmailConfiguration();

                email.ToEmail = allEmails;
                var title = data.DEVIATION_NO + "( " + data.TITLE_OF_DEVIATION + ")";
                email.Subject = "Initial Assessment is required for newly raised Deviation for Deviation No: " + title;
                email.Body = MailContent.RaisedDeviationDV(title);

                await _emailService.SendEmailAsync(email);
            }

            // send notification
            var viewers = await _notificationConfigureService.GetNotificationUsers(47);
            if (viewers.Count > 0)
            {
                NOTIFICATION noti = new()
                {
                    Viewers = viewers,

                    LINK = "/Deviation/InitialAssessment/Index",
                    NOTIFICATION_TITLE = "Initial Assessment is required for newly raised Deviation",
                    NOTIFICATION_BODY = "Take initial assessment for newly raised deviation with deviaiton no: " + model.DEVIATION_NO,
                    USER_ID = Convert.ToInt32(model.RAISE_BY)
                };

                try
                {
                    await _notificationService.AddOrUpdateNotification(noti);
                    return viewers;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                }
            }
            return null;
        }

        public async Task<string> GetDVRaises(ReportParams model)
        {
            var query = @"SELECT
                DEVIATION_NO,
                TITLE_OF_DEVIATION,
                DEPARTMENT,
                FACTORY,
                FN_EMPLOYEE_NAME(RAISE_BY) RAISE_BY,
                TITLE_OF_DEVIATION,
                CLASSIFICATION,
                TO_CHAR(OCCURRENCE_DATE, 'DD/MM/YYYY') OCCURRENCE_DATE,
                IS_SUBMIT
           FROM DV_RAISE
           WHERE RAISE_BY = :param1";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (OCCURRENCE_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (OCCURRENCE_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }
            if (!string.IsNullOrWhiteSpace(model.SUBMIT_STATUS))
            {
                query += " AND IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY DEVIATION_NO DESC";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { model.USER_ID })));
        }

        public async Task DeleteAttachment(int aTTACHMENT_ID)
        {
            _unitOfWork.Repository<DV_ATTACHMENT>()
               .Remove(aTTACHMENT_ID);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}