using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels.Deviation;
using EQMS.Repository;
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
    public class CapaExecutionService : BaseService<DV_CAPA_EXECUTION>, ICapaExecutionService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<DV_CAPA_EXECUTION> _repository;
        private readonly INotificationConfigurationService _notificationConfigureService;
        private readonly IBaseService<USER_INFO> _userService;

        public CapaExecutionService(IUnitOfWork unitOfWork,
            ICommonServices commonService,
            IEmailService emailService,
            INotificationService notificationService,
            ILogError logger,
            IBaseService<USER_INFO> userService,
            INotificationConfigurationService notificationConfigureService) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _logger = logger;
            _userService = userService;
            _repository = _unitOfWork.Repository<DV_CAPA_EXECUTION>();
            _notificationConfigureService = notificationConfigureService;
        }

        public async Task<string> GetDeviationList(int userId)
        {
            var query = @"SELECT A.DEVIATION_NO,
                     A.TITLE_OF_DEVIATION,
                     FN_USER_NAME (A.RAISE_BY) RAISE_BY_NAME,
                     A.RAISE_BY
                FROM DV_RAISE A, DV_INVESTIGATION B, DV_QUALITY_APPROVAL C
               WHERE     A.DEVIATION_NO = B.DEVIATION_NO
                     AND A.DEVIATION_NO = C.DEVIATION_NO
                     AND C.IS_SUBMIT = 'Y'
                     AND C.STATUS = 'Approved'
                     AND B.INVESTIGATE_BY = :param1
                     AND A.DEVIATION_NO NOT IN (SELECT D.DEVIATION_NO
                                                  FROM DV_CAPA_EXECUTION D
                                                 WHERE D.IS_SUBMIT = 'Y')
            ORDER BY A.DEVIATION_NO";

            var parameters = new Dictionary<string, string> { { ":param1", userId.ToString() } };

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, parameters));
        }

        public async Task<string> GetReviewData(string deviationNo)
        {
            var query = @"SELECT A.ID,
                   A.DEVIATION_NO,
                   FN_EMPLOYEE_NAME(A.UPDATED_BY)UPDATED_BY,
                   A.UPDATED_DATE,
                   TO_CHAR (A.UPDATED_DATE, 'DD/MM/YYYY') AS UPDATED_DATE_VW,
                   B.RAISE_BY,
                   A.IS_SUBMIT,
                   A.FINAL_REVIWER_ID,
                   FN_EMPLOYEE_NAME(A.FINAL_REVIWER_ID)FINAL_REVIWER_NAME
              FROM DV_CAPA_EXECUTION A
              JOIN DV_RAISE B ON A.DEVIATION_NO = B.DEVIATION_NO
              AND A.DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }

        public async Task<string> GetCapa(string DEVIATION_NO)
        {
            var query = @"SELECT A.ID,
                                   A.DEVIATION_NO,
                                   A.INVESTIGATION_ID,
                                   A.ACTION,
                                   A.RESPONSIBILITY,
                                   FN_EMPLOYEE_NAME (A.RESPONSIBILITY) AS RESPONSIBILITY_NAME,
                                   TO_CHAR (A.TARGET_DATE, 'DD/MM/YYYY') AS TARGET_DATE,
                                   A.TYPE,
                                   A.STATUS,
                                   B.IS_SUBMIT,
                                   A.REMARKS,
                                   TO_CHAR (A.COMPLETION_DATE, 'DD/MM/YYYY') AS COMPLETION_DATE
                              FROM DV_CAPA_PLAN A
                              LEFT JOIN DV_CAPA_EXECUTION B ON A.DEVIATION_NO = B.DEVIATION_NO
                             WHERE A.DEVIATION_NO = :DEVIATION_NO
                                        ORDER BY TYPE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { DEVIATION_NO })));
        }

        public async Task<string> GetDeviationRaiser()
        {
            var query = @"SELECT RAISE_BY
                          FROM  DV_RAISE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetFunctionalApprover(string id)
        {
            var query = @"SELECT ID,
                   DEVIATION_NO,
                   INVESTIGATION_ID,
                   APPROVER_ID
              FROM DV_FUNCTIONAL_APPROVER
             WHERE INVESTIGATION_ID = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { id })));
        }

        public async Task Add(DV_CAPA_EXECUTION model, List<DV_CAPA_PLAN> capaPlans)
        {
            var crId = GetLastId("DV_CAPA_EXECUTION", "ID");
            model.ID = ++crId;

            if (model.ATTACHMENTs.Count > 0)
                _unitOfWork.Repository<DV_ATTACHMENT>().AddRange(model.ATTACHMENTs.ToList());

            _unitOfWork.Repository<DV_CAPA_EXECUTION>().Add(model);

            // Add the associated CAPA plans
            foreach (var plan in capaPlans)
            {
                _unitOfWork.Repository<DV_CAPA_PLAN>().Edit(plan);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(DV_CAPA_EXECUTION model, List<DV_CAPA_PLAN> capaPlans)
        {
            _unitOfWork.Repository<DV_CAPA_PLAN>().UpdateRange(capaPlans);

            if (model.ATTACHMENTs.Count > 0)
                _unitOfWork.Repository<DV_ATTACHMENT>().AddRange(model.ATTACHMENTs.ToList());

            _repository.Edit(model);

            if (model.IS_SUBMIT == "Y")
            {
                var dvFinalReview = await _unitOfWork.Repository<DV_QA_FINAL_REVIEW>()
                    .Get(e => e.DEVIATION_NO == model.DEVIATION_NO && e.IS_SUBMIT == "Y" && e.STATUS == "Rejected")
                    .FirstOrDefaultAsync();

                if (dvFinalReview != null && dvFinalReview.STATUS == "Rejected")
                {
                    dvFinalReview.IS_SUBMIT = "N";
                    _unitOfWork.Repository<DV_QA_FINAL_REVIEW>().Edit(dvFinalReview);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            if (model.IS_SUBMIT == "Y") await SendMailAndNotification(model);
        }

        public async Task SendMailAndNotification(DV_CAPA_EXECUTION model)
        {
            var userId = model.FINAL_REVIWER_ID;
            if (userId != null)
            {
                // send email to HoQ members
                EmailConfiguration email = new EmailConfiguration();
                NOTIFICATION noti = new NOTIFICATION();

                // Find the user by ID
                var user = await _userService.FindAsync(userId.Value);
                if (user != null && !string.IsNullOrEmpty(user.EMAIL))
                {
                    email.ToEmail = user.EMAIL + ";";
                    noti.Viewers.Add(userId.ToString());
                }

                var query = @"SELECT DEVIATION_NO, TITLE_OF_DEVIATION
                      FROM DV_RAISE WHERE DEVIATION_NO = :param1";

                var data = (await _commonService.GetDataTableAsyn(query,
                    _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
                    .ToList<DeviationVM>()
                    .FirstOrDefault();

                if (!string.IsNullOrEmpty(email.ToEmail))
                {
                    var title = data.DEVIATION_NO + "( " + data.TITLE_OF_DEVIATION + ")";
                    email.Subject = "CAPA Execution has been completed for new Deviation: " + title;
                    email.Body = MailContent.CapaExecution(title);

                    await _emailService.SendEmailAsync(email);
                }

                //send notification to HoQ members
                noti.NOTIFICATION_POLICY_ID = 1;
                // also add a link here
                noti.NOTIFICATION_TITLE = "CAPA Execution has been completed for new Deviation";
                noti.NOTIFICATION_BODY = "Provide QA Final Review for Deviation: " + model.DEVIATION_NO;
                noti.NOTIFICATION_DATE = DateTime.Now;
                noti.LINK = "/Deviation/QAFinalApproval/Index";
                noti.USER_ID = Convert.ToInt32(model.FINAL_REVIWER_ID);
                try
                {
                    var newUsers =
                    await _notificationService.AddOrUpdateNotification(noti);
                    model.NotificationUsers = noti.Viewers;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    throw new Exception("Cannot send Notification");
                }
            }
        }

        public async Task DeleteAttachment(int aTTACHMENT_ID)
        {
            _unitOfWork.Repository<DV_ATTACHMENT>()
               .Remove(aTTACHMENT_ID);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<string> GetFilteredReview(ReportParams model)
        {
            var query = @"SELECT B.ID,
                           A.DEVIATION_NO,
                           B.IS_SUBMIT,
                           FN_USER_NAME(A.RAISE_BY) RAISE_BY_NAME,
                           A.OCCURRENCE_DATE,
                           A.FACTORY,
                           A.TITLE_OF_DEVIATION,
                           A.CLASSIFICATION
                      FROM DV_RAISE A, DV_CAPA_EXECUTION B
                      WHERE A.DEVIATION_NO = B.DEVIATION_NO
                        AND B.UPDATED_BY = :param1";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (A.OCCURRENCE_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (A.OCCURRENCE_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }
            if (!string.IsNullOrWhiteSpace(model.SUBMIT_STATUS))
            {
                query += " AND B.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY DEVIATION_NO DESC";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] {model.USER_ID})));
        }
    }
}