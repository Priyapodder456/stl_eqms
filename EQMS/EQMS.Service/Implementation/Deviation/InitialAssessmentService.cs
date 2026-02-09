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
    public class InitialAssessmentService : BaseService<DV_INITIAL_ASSESSMENT>, IInitialAssessmentService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<DV_INITIAL_ASSESSMENT> _repository;
        private readonly IRepository<DV_INVESTIGATION_TEAM> _repositoryTV;
        private readonly INotificationConfigurationService _notificationConfigureService;
        private readonly IBaseService<USER_INFO> _userService;

        public InitialAssessmentService(IUnitOfWork unitOfWork,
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
            _repository = _unitOfWork.Repository<DV_INITIAL_ASSESSMENT>();
            _repositoryTV = _unitOfWork.Repository<DV_INVESTIGATION_TEAM>();
            _notificationConfigureService = notificationConfigureService;
        }

        public async Task<string> GetDeviationList(int userId)
        {
            var query = @" SELECT DEVIATION_NO,
                            TITLE_OF_DEVIATION,
                            CLASSIFICATION,
                            DESCRIPTION,
                            OCCURRENCE_DATE,
                            RAISED_DATE,
                            DEVIATION_TYPE,
                            FACTORY,
                            DEPARTMENT,
                            PRODUCT_CODE,
                            QUANTITY,
                            BATCH_NO,
                            MFG_DATE,
                            EXP_DATE,
                            MANUFACTURED_BY,
                            UNIT,
                            IMMEDIATE_ACTION,
                            ASSIGNED_TO,
                            IS_SUBMIT,
                            SUPPLIER,
                            CONTRACT_MANUFACTURER,
                            FN_USER_NAME(RAISE_BY) AS RAISE_BY_NAME,
                            RAISE_BY
                        FROM DV_RAISE
                        WHERE IS_SUBMIT = 'Y'
                        AND ASSIGNED_TO = :UserId
                        AND DEVIATION_NO NOT IN (
                            SELECT DEVIATION_NO
                            FROM DV_INITIAL_ASSESSMENT
                            WHERE IS_SUBMIT = 'Y'
                            )
                        ORDER BY DEVIATION_NO";

            var parameters = new Dictionary<string, string> { { ":UserId", userId.ToString() } };

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, parameters));
        }

        public async Task<string> GetInvestigationTeam(string deviationNo)
        {
            var query = @"SELECT ID,
                           A.DEVIATION_NO,
                           A.USER_ID,
                           A.INVESTIGATOR_TYPE,
                           B.DESIGNATION,
                           B.DEPARTMENT
                      FROM DV_INVESTIGATION_TEAM A,USER_INFO B
                      WHERE A.USER_ID=B.USER_ID
                      AND A.DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }

        public async Task<string> GetPrveDeviationNo(string deviationNo)
        {
            var query = @"SELECT DEVIATION_NO
                          FROM DV_RAISE
                          WHERE DEVIATION_NO <> :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }

        public async Task<string> GetReviewData(string deviationNo)
        {
            var query = @"SELECT A.ID,
                           A.DEVIATION_NO,
                           --FN_USER_NAME(B.RAISE_BY) RAISE_BY,
                            FN_USER_NAME(B.RAISE_BY) RAISE_BY_NAME,
                           A.IMPACT_ASSESSMENT,
                           A.RECOMMENDATION,
                           A.IS_SUBMIT,
                           FN_EMPLOYEE_NAME(A.ASSESS_BY) ASSESS_BY,
                           TO_CHAR(A.ASSESS_DATE, 'DD/MM/YYYY') ASSESS_DATE,
                           TO_CHAR(A.ENTRY_DATE, 'DD/MM/YYYY') ENTRY_DATE,
                           A.REPEAT_OCCURRENCE,
                           A.PREVIOUS_DEVIATION_NO,
                           A.CATEGORIZATION
                              FROM DV_INITIAL_ASSESSMENT A,DV_RAISE B
                                WHERE A.DEVIATION_NO = B.DEVIATION_NO
                                AND A.DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }

        public async Task<string> GetDeviationRaiser()
        {
            var query = @"SELECT RAISE_BY
                          FROM  DV_RAISE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetAssessment(string deviationNo)
        {
            var query = @"SELECT ID,
                        DEVIATION_NO,
                        IMPACT_ASSESSMENT,
                        RECOMMENDATION,
                        ASSESS_BY,
                        ASSESS_DATE,
                        IS_SUBMIT,
                        ENTRY_DATE,
                        CATEGORIZATION,
                        REPEAT_OCCURRENCE,
                        PREVIOUS_DEVIATION_NO,
                   CASE
                      WHEN IS_SUBMIT = 'Y' THEN 'Submitted'
                      ELSE 'Draft'
                   END
                      COMPLAINT_STATUS
              FROM DV_INITIAL_ASSESSMENT
             WHERE DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }


        public async Task Add(DV_INITIAL_ASSESSMENT model)
        {
            model.ID = _commonService.GetLastId("DV_INITIAL_ASSESSMENT", "ID") + 1;
            var invId = _commonService.GetLastId("DV_INVESTIGATION_TEAM", "ID") + 1;
            foreach (var item in model.DV_INVESTIGATION_TEAMs)
            {
                item.ID = invId++;
                item.DEVIATION_NO = model.DEVIATION_NO;
            }
            _repository.Add(model);
            await _unitOfWork.SaveChangesAsync();
            _repositoryTV.AddRange(model.DV_INVESTIGATION_TEAMs.ToList());
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(DV_INITIAL_ASSESSMENT model)

        {
            // Get the last ID used in the DV_INVESTIGATION_TEAM table
            var invId = GetLastId("DV_INVESTIGATION_TEAM", "ID");

            if (model.DV_INVESTIGATION_TEAMs != null)
            {
                // Get existing investigation team IDs for the given deviation number
                var existingInvIds = await _unitOfWork.Repository<DV_INVESTIGATION_TEAM>()
                    .Get(e => e.DEVIATION_NO == model.DEVIATION_NO)
                    //.Select(e => e.ID)
                    .ToListAsync();

                _unitOfWork.Repository<DV_INVESTIGATION_TEAM>().RemoveRange(existingInvIds);

                foreach (var item in model.DV_INVESTIGATION_TEAMs)
                {
                    item.ID = ++invId;
                    item.DEVIATION_NO = model.DEVIATION_NO;
                }
                _unitOfWork.Repository<DV_INVESTIGATION_TEAM>().AddRange(model.DV_INVESTIGATION_TEAMs.ToList());
            }
            // Save changes to the DV_INVESTIGATION_TEAM table
            await _unitOfWork.SaveChangesAsync();
            // Update the main DV_INITIAL_ASSESSMENT entity
            var oldData = await _unitOfWork.Repository<DV_INITIAL_ASSESSMENT>()
               .Get(e => e.ID == model.ID)
               .AsNoTracking()
               .FirstOrDefaultAsync();

            model.ENTRY_DATE = oldData.ENTRY_DATE;

            if (oldData == null)
            {
                throw new Exception("Not Found!");
            }

            _unitOfWork.Repository<DV_INITIAL_ASSESSMENT>().Edit(model);

            await _unitOfWork.SaveChangesAsync();
            if (model.IS_SUBMIT == "Y") await SendMailAndNotification(model);
        }

        //public async Task SendMailAndNotification(DV_INITIAL_ASSESSMENT model)
        //{
        //    var emails = await _notificationConfigureService.GetEmails(52);

        //    var query = @"SELECT DEVIATION_NO, TITLE_OF_DEVIATION
        //                FROM DV_RAISE WHERE DEVIATION_NO = :param1";

        //    var data = (await _commonService.GetDataTableAsyn(query,
        //        _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
        //        .ToList<DeviationVM>()
        //        .FirstOrDefault();

        //    if (!string.IsNullOrEmpty(emails))
        //    {
        //        EmailConfiguration email = new EmailConfiguration();
        //        email.ToEmail = emails;
        //        var title = data.DEVIATION_NO + "( " + data.TITLE_OF_DEVIATION + ")";
        //        email.Subject = "Investigation & CAPA is required for new Deviation: " + title;
        //        email.Body = MailContent.InitialAssessmentDV(title);

        //        await _emailService.SendEmailAsync(email);
        //    }
        //    // send notification
        //    var viewers = await _notificationConfigureService.GetNotificationUsers(52);
        //    if (viewers.Count > 0)
        //    {
        //        NOTIFICATION noti = new()
        //        {
        //            Viewers = viewers,
        //            NOTIFICATION_TITLE = "Investigation & CAPA is required",
        //            NOTIFICATION_BODY = "Provide Investigation & CAPA for Deviation: " + model.DEVIATION_NO
        //        };
        //        try
        //        {
        //            await _notificationService.AddOrUpdateNotification(noti);
        //            model.NotificationUsers = viewers;
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.Error(ex);
        //        }
        //    }
        //}
        private async Task SendMailAndNotification(DV_INITIAL_ASSESSMENT model)
        {
            var userIds = model.DV_INVESTIGATION_TEAMs.Select(e => e.USER_ID).ToList();
            if (userIds.Count > 0)
            {
                // send email to HoQ members
                EmailConfiguration email = new EmailConfiguration();
                NOTIFICATION noti = new NOTIFICATION();

                email.ToEmail = "";
                foreach (var userId in userIds)
                {
                    var user = await _userService.FindAsync(userId);
                    email.ToEmail += user?.EMAIL + ";";

                    noti.Viewers.Add(userId.ToString());
                }

                email.ToEmail = email.ToEmail[..^1];

                var query = @"SELECT DEVIATION_NO, TITLE_OF_DEVIATION
                        FROM DV_RAISE WHERE DEVIATION_NO = :param1";

                var data = (await _commonService.GetDataTableAsyn(query,
                    _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
                    .ToList<DeviationVM>()
                    .FirstOrDefault();

                var title = data.DEVIATION_NO + "( " + data.TITLE_OF_DEVIATION + ")";

                email.Subject = "Investigation & CAPA is required for new Deviation: " + title;
                email.Body = MailContent.InitialAssessmentDV(title);
                try
                {
                    await _emailService.SendEmailAsync(email);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    throw new Exception("Cannot not send mail");
                }

                //send notification to HoQ members
                noti.NOTIFICATION_POLICY_ID = 1;
                // also add a link here
                noti.NOTIFICATION_TITLE = "Investigation & CAPA is required";
                noti.LINK = "/Deviation/InvestigationCapa/Index";
                noti.NOTIFICATION_BODY = "Provide Investigation & CAPA for Deviation: " + model.DEVIATION_NO;
                noti.NOTIFICATION_DATE = DateTime.Now;
                noti.USER_ID = Convert.ToInt32(model.ASSESS_BY);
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

        public async Task<string> GetFilteredReview(ReportParams model, int userId)
        {
            var query = @"SELECT B.ID,
                        A.DEVIATION_NO,
                        B.IS_SUBMIT,
                        B.CATEGORIZATION,
                        B.REPEAT_OCCURRENCE,
                        B.ASSESS_BY,
                        FN_USER_NAME(A.RAISE_BY) RAISE_BY_NAME,
                        A.OCCURRENCE_DATE,
                        A.FACTORY,
                        A.TITLE_OF_DEVIATION,
                        TO_CHAR(B.ASSESS_DATE, 'DD/MM/YYYY') ASSESS_DATE,
                        TO_CHAR(B.ENTRY_DATE, 'DD/MM/YYYY') ENTRY_DATE,
                        A.CLASSIFICATION
                  FROM DV_RAISE A,DV_INITIAL_ASSESSMENT B
                  WHERE A.DEVIATION_NO = B.DEVIATION_NO
                  AND B.ASSESS_BY = :userId";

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
            var parameters = new Dictionary<string, string>
            {
                { ":userId", userId.ToString() }
            };
            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, parameters));
        }
    }
}