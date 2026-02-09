using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Repository;
using EQMS.Repository.Interface;
using EQMS.Repository.UnitOfWork;
using EQMS.Service.Interface.Deviation;
using EQMS.Service.Interface.Security;
using EQMS.Utility;
using EQMS.Utility.Static;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Service.Implementation.Deviation
{
    public class QaFinalApprovalService : BaseService<DV_QA_FINAL_REVIEW>, IQaFinalApprovalService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<DV_QA_FINAL_REVIEW> _repository;
        private readonly INotificationConfigurationService _notificationConfigureService;

        public QaFinalApprovalService(IUnitOfWork unitOfWork,
            ICommonServices commonService,
            IEmailService emailService,
            INotificationService notificationService,
            ILogError logger,
            INotificationConfigurationService notificationConfigureService) : base(unitOfWork, commonService)
        {
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _repository = unitOfWork.Repository<DV_QA_FINAL_REVIEW>();
            _notificationConfigureService = notificationConfigureService;
        }

        public async Task<string> GetPendingDeviationList(string userId)
        {
            var query = @"SELECT A.DEVIATION_NO,
                     A.TITLE_OF_DEVIATION,
                     FN_USER_NAME (A.RAISE_BY) RAISE_BY_NAME,
                     A.RAISE_BY
                FROM DV_RAISE A, DV_CAPA_EXECUTION B
               WHERE     A.DEVIATION_NO = B.DEVIATION_NO
                     AND B.IS_SUBMIT = 'Y'
                     AND B.FINAL_REVIWER_ID = :param1
                     AND A.DEVIATION_NO NOT IN (SELECT C.DEVIATION_NO
                                                  FROM DV_QA_FINAL_REVIEW C
                                                 WHERE C.IS_SUBMIT = 'Y')
            ORDER BY A.DEVIATION_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                        _commonService.AddParameter(new string[] { userId }))
                );
        }

        public async Task<string> GetDetails(string deviationNo)
        {
            var query = @"SELECT A.ID,
                    A.DEVIATION_NO,
                    A.APPROVED_BY,
                    FN_USER_NAME(B.RAISE_BY) RAISE_BY_NAME,
                    FN_EMPLOYEE_NAME(A.APPROVED_BY) APPROVED_BY_NAME,
                    TO_CHAR(A.APPROVED_DATE, 'DD/MM/YYYY') APPROVED_DATE_VW,
                    A.COMMENTS,
                    A.IS_SUBMIT,
                    A.STATUS
              FROM DV_QA_FINAL_REVIEW A,DV_RAISE B
                                WHERE A.DEVIATION_NO = B.DEVIATION_NO
                                AND A.DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }

        public async Task Add(DV_QA_FINAL_REVIEW model)
        {
            model.ID = _commonService.GetLastId("DV_QA_FINAL_REVIEW", "ID") + 1;
            model.IS_SUBMIT = "N";
            model.ENTRY_DATE = DateTime.Now;

            _repository.Add(model);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(DV_QA_FINAL_REVIEW model)
        {
            var oldData = await _repository.Get()
                .Where(e => e.DEVIATION_NO == model.DEVIATION_NO && e.ID == model.ID)
                .AsNoTracking()
                .FirstOrDefaultAsync() ?? throw new Exception("Not Found!");

            model.ENTRY_DATE = oldData.ENTRY_DATE;

            //if (model.IS_SUBMIT == "Y" && model.STATUS == "Reject")
            //{
            //    var item = await _unitOfWork.Repository<DV_CAPA_IMPLEMENTATION>().Get()
            //        .Where(e => e.DEVIATION_NO == model.DEVIATION_NO)
            //        .FirstOrDefaultAsync();

            //    item.IS_SUBMIT = "N";
            //    _unitOfWork.Repository<DV_CAPA_IMPLEMENTATION>().Edit(item);
            //}

            _repository.Edit(model);

            if (model.IS_SUBMIT == "Y" && model.STATUS == "Rejected")
            {
                var dvCapaExecution = await _unitOfWork.Repository<DV_CAPA_EXECUTION>()
                    .Get(e => e.DEVIATION_NO == model.DEVIATION_NO && e.IS_SUBMIT == "Y")
                    .FirstOrDefaultAsync();

                var dvFinalReview = await _unitOfWork.Repository<DV_QA_FINAL_REVIEW>()
                    .Get(e => e.DEVIATION_NO == model.DEVIATION_NO && e.IS_SUBMIT == "Y")
                    .FirstOrDefaultAsync();

                if (dvCapaExecution != null)
                {
                    dvCapaExecution.IS_SUBMIT = "N";
                    _unitOfWork.Repository<DV_CAPA_EXECUTION>().Edit(dvCapaExecution);

                    //model.IS_SUBMIT = "N";
                    //_repository.Edit(model);
                }
            }
            await _unitOfWork.SaveChangesAsync();

            if (model.IS_SUBMIT == "Y")
            {
                if (model.STATUS == "Rejected")
                {
                    await SendRejctMailAndNotification(model);
                }
                else
                {
                    await SendMailAndNotification(model);
                }
            }
        }

        public async Task SendMailAndNotification(DV_QA_FINAL_REVIEW model)
        {
            var emails = await _notificationConfigureService.GetEmails(61);
            if (!string.IsNullOrEmpty(emails))
            {
                EmailConfiguration email = new EmailConfiguration();
                email.ToEmail = emails;
                email.Subject = "Final Approval by QA has been completed for " + model.DEVIATION_NO;
                email.Body = MailContent.QAFinalApprovalDV(model.DEVIATION_NO);

                await _emailService.SendEmailAsync(email);
            }
            // send notification
            var viewers = await _notificationConfigureService.GetNotificationUsers(61);
            if (viewers.Count > 0)
            {
                NOTIFICATION noti = new()
                {
                    Viewers = viewers,
                    NOTIFICATION_TITLE = "QA Final Approval has been completed",
                    NOTIFICATION_BODY = "QA Final Approval has been completed for " + model.DEVIATION_NO
                };
                try
                {
                    await _notificationService.AddOrUpdateNotification(noti);
                    model.NotificationUsers = viewers;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                }
            }
        }

        public async Task SendRejctMailAndNotification(DV_QA_FINAL_REVIEW model)
        {
            var emails = await _notificationConfigureService.GetEmails(50);

            if (!string.IsNullOrEmpty(emails))
            {
                EmailConfiguration email = new EmailConfiguration();
                email.ToEmail = emails;
                email.Subject = "CAPA Implementation has been rejected for deviation no " + model.DEVIATION_NO;
                email.Body = MailContent.QAFinalApprovalDV(model.DEVIATION_NO);

                await _emailService.SendEmailAsync(email);
            }
            // send notification
            var viewers = await _notificationConfigureService.GetNotificationUsers(50);
            if (viewers.Count > 0)
            {
                NOTIFICATION noti = new()
                {
                    Viewers = viewers,
                    NOTIFICATION_TITLE = "CAPA Implementation has been rejected",
                    NOTIFICATION_BODY = "CAPA Implementation has been rejected for " + model.DEVIATION_NO
                };
                try
                {
                    await _notificationService.AddOrUpdateNotification(noti);
                    model.NotificationUsers = viewers;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                }
            }
        }

        public async Task<string> GetSearchData(ReportParams model)
        {
            var query = @"SELECT A.DEVIATION_NO,
                   B.TITLE_OF_DEVIATION,
                   COMMENTS,
                   FN_EMPLOYEE_NAME (APPROVED_BY) APPROVED_BY_NAME,
                   TO_CHAR (APPROVED_DATE, 'DD/MM/YYYY') APPROVED_DATE,
                   A.IS_SUBMIT,
                   B.RAISE_BY,
                   A.STATUS
              FROM DV_QA_FINAL_REVIEW A, DV_RAISE B
             WHERE A.DEVIATION_NO = B.DEVIATION_NO
               AND A.APPROVED_BY = :param1";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (A.APPROVED_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (A.APPROVED_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }
            if (!string.IsNullOrWhiteSpace(model.SUBMIT_STATUS))
            {
                query += " AND A.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY DEVIATION_NO DESC";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] {model.USER_ID})));
        }
    }
}