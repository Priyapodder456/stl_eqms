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
    public class CapaQualityApprovalService : BaseService<DV_QUALITY_APPROVAL>, ICapaQualityApprovalService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly IBaseService<USER_INFO> _userService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<DV_HOP_REVIEW> _repository;
        private readonly INotificationConfigurationService _notificationConfigureService;

        public CapaQualityApprovalService(IUnitOfWork unitOfWork, ICommonServices commonService,
            IEmailService emailService, IBaseService<USER_INFO> userService,
            INotificationService notificationService,
            ILogError logger, INotificationConfigurationService notificationConfigurationService) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
            _notificationConfigureService = notificationConfigurationService;
        }

        public async Task<string> GetDeviationList(string userId)
        {
            var query = @"SELECT A.DEVIATION_NO,
                            B.TITLE_OF_DEVIATION,
                            B.ID,
                            B.DEVIATION_NO,
                            B.RAISE_BY,
                            B.TITLE_OF_DEVIATION,
                            B.CLASSIFICATION,
                            B.DESCRIPTION,
                            B.OCCURRENCE_DATE,
                            B.RAISED_DATE,
                            B.DEVIATION_TYPE,
                            B.FACTORY,
                            B.DEPARTMENT,
                            B.PRODUCT_CODE,
                            B.QUANTITY,
                            B.BATCH_NO,
                            B.MFG_DATE,
                            B.EXP_DATE,
                            B.MANUFACTURED_BY,
                            B.UNIT,
                            B.IMMEDIATE_ACTION,
                            B.ASSIGNED_TO,
                            B.IS_SUBMIT,
                            B.SUPPLIER,
                            B.CONTRACT_MANUFACTURER,
                            FN_USER_NAME (B.RAISE_BY) AS RAISE_BY_NAME
            FROM DV_INVESTIGATION A, DV_RAISE B
            WHERE A.DEVIATION_NO = B.DEVIATION_NO
            AND (SELECT COUNT (*)
                                    FROM DV_FUNCTIONAL_APPROVER
                                   WHERE DEVIATION_NO = A.DEVIATION_NO) =
                                    (SELECT COUNT (*)
                                       FROM DV_FUNCTIONAL_APPROVAL
                                      WHERE     DEVIATION_NO = A.DEVIATION_NO
                                            AND STATUS = 'Approved'
                                            AND IS_SUBMIT = 'Y')

                 AND A.IS_SUBMIT = 'Y'
                 AND A.QUALITY_APPROVER_ID = :param1
                 AND A.DEVIATION_NO NOT IN
                        (SELECT DEVIATION_NO
                           FROM DV_QUALITY_APPROVAL QA
                          WHERE QA.IS_SUBMIT = 'Y')
        ORDER BY A.DEVIATION_NO DESC";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                        _commonService.AddParameter(new string[] { userId })));
        }

        public async Task<string> GetReviewData(string deviationNo)
        {
            var query = @"SELECT ID,
                           DEVIATION_NO,
                           COMMENTS,
                           STATUS,
                           APPROVED_BY,
                           FN_USER_NAME (APPROVED_BY) AS APPROVED_BY_NAME,
                           APPROVE_DATE,
                           TO_CHAR(APPROVE_DATE, 'DD/MM/YYYY') APPROVE_DATE_VW,
                           IS_SUBMIT
                      FROM DV_QUALITY_APPROVAL
                    WHERE DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }

        public async Task<string> GetDeviationRaiser()
        {
            var query = @"SELECT RAISE_BY
                          FROM  DV_RAISE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task Add(DV_QUALITY_APPROVAL model)
        {
            var crId = GetLastId("DV_QUALITY_APPROVAL", "ID");
            model.ID = ++crId;
            _unitOfWork.Repository<DV_QUALITY_APPROVAL>().Add(model);
            await _unitOfWork.SaveChangesAsync();
        }
 
        public async Task<ICollection<string>> Update(DV_QUALITY_APPROVAL model)
        {
            model.APPROVE_DATE = DateTime.Now;
            var oldData = await _unitOfWork.Repository<DV_QUALITY_APPROVAL>()
            .Get(e => e.ID == model.ID)
            .AsNoTracking()
            .FirstOrDefaultAsync();

            if (oldData == null)
            {
                throw new Exception("Not Found!");
            }

            _unitOfWork.Repository<DV_QUALITY_APPROVAL>().Edit(model);
            if (model.IS_SUBMIT == "Y")
            {
                if (model.STATUS == "Rejected- Investigation &/or CAPA")
                {
                    var dvInvestigation = await _unitOfWork.Repository<DV_INVESTIGATION>()
                        .Get(e => e.DEVIATION_NO == model.DEVIATION_NO && e.IS_SUBMIT == "Y")
                        .FirstOrDefaultAsync();
                    if (dvInvestigation != null)
                    {
                        dvInvestigation.IS_SUBMIT = "N";
                        _unitOfWork.Repository<DV_INVESTIGATION>().Edit(dvInvestigation);
                    }
                }
                if (model.STATUS == "Approved")
                {
                    var capaExecution = await _unitOfWork.Repository<DV_CAPA_EXECUTION>()
                        .Get(e => e.DEVIATION_NO == model.DEVIATION_NO && e.IS_SUBMIT == "Y")
                        .FirstOrDefaultAsync();

                    if (capaExecution != null)
                    {
                        capaExecution.IS_SUBMIT = "N";
                        _unitOfWork.Repository<DV_CAPA_EXECUTION>().Edit(capaExecution);
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync();

            if (model.IS_SUBMIT == "Y")
            {
                if (model.STATUS == "Approved")
                {
                    await SendMailAndNotification(model);
                }
                else if (model.STATUS == "Rejected- Investigation &/or CAPA")
                {
                    await SendMailAndNotificationRej(model);
                }
            }

            return null;
        }

        public async Task SendMailAndNotification(DV_QUALITY_APPROVAL model)
        {
            // Get all investigators from CAPA plan
            var investigatorQuery = @"SELECT RESPONSIBILITY
                              FROM DV_CAPA_PLAN
                              WHERE DEVIATION_NO = :param1";

            var capaPlans = (await _commonService.GetDataTableAsyn(investigatorQuery,
                _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
                .ToList<DV_CAPA_PLAN>();

            if (capaPlans?.Any() == true)
            {
                // Get deviation details
                var deviationQuery = @"SELECT DEVIATION_NO, TITLE_OF_DEVIATION
                           FROM DV_RAISE WHERE DEVIATION_NO = :param1";

                var deviationData = (await _commonService.GetDataTableAsyn(deviationQuery,
                    _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
                    .ToList<DeviationVM>()
                    .FirstOrDefault();

                if (deviationData != null)
                {
                    var title = deviationData.DEVIATION_NO + "( " + deviationData.TITLE_OF_DEVIATION + ")";

                    // Create email configuration for multiple recipients
                    EmailConfiguration email = new EmailConfiguration
                    {
                        Subject = "QA Approval has been finished for new Deviation: " + title,
                        Body = MailContent.DV_Quality_Approval(title)
                    };

                    var emailList = new List<string>();

                    // Process each CAPA plan with responsibility
                    foreach (var capaPlan in capaPlans.Where(p => p.RESPONSIBILITY != null))
                    {
                        var user = await _userService.FindAsync(Convert.ToInt32(capaPlan.RESPONSIBILITY));
                        if (user?.EMAIL != null)
                        {
                            emailList.Add(user.EMAIL);

                            // Create individual notification for each user
                            NOTIFICATION noti = new()
                            {
                                Viewers = new List<string> { capaPlan.RESPONSIBILITY.ToString() },
                                NOTIFICATION_POLICY_ID = 1,
                                NOTIFICATION_TITLE = "QA Approval has been finished for new deviation",
                                NOTIFICATION_BODY = "Please take necessary steps for CAPA Execution for new Deviation Number: " + model.DEVIATION_NO,
                                NOTIFICATION_DATE = DateTime.Now,
                                LINK = "/Deviation/CapaExecution/Index",
                                COMPANY_ID = 1,
                                UNIT_ID = 1,
                                USER_ID = Convert.ToInt32(capaPlan.RESPONSIBILITY),
                                STATUS = Status.Active
                            };

                            try
                            {
                                await _notificationService.AddOrUpdateNotification(noti);
                                model.NotificationUsers = noti.Viewers;
                            }
                            catch (Exception ex)
                            {
                                _logger.Error(ex);
                                // Log error but continue processing other notifications
                            }
                        }
                    }

                    // Send combined email if we have any valid email addresses
                    if (emailList.Any())
                    {
                        email.ToEmail = string.Join(";", emailList);

                        try
                        {
                            await _emailService.SendEmailAsync(email);
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(ex);
                            throw new Exception("Cannot send mail", ex);
                        }
                    }
                }
            }
        }

        public async Task SendMailAndNotificationRej(DV_QUALITY_APPROVAL model)
        {
            // Get investigator ID from investigation table
            var investigatorQuery = @"SELECT INVESTIGATE_BY
                            FROM DV_INVESTIGATION
                            WHERE DEVIATION_NO = :param1";

            var investigator = (await _commonService.GetDataTableAsyn(investigatorQuery,
                _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
                .ToList<DV_INVESTIGATION>()
                .FirstOrDefault();

            if (investigator?.INVESTIGATE_BY != null)
            {
                // Get deviation details
                var deviationQuery = @"SELECT DEVIATION_NO, TITLE_OF_DEVIATION
                            FROM DV_RAISE WHERE DEVIATION_NO = :param1";

                var deviationData = (await _commonService.GetDataTableAsyn(deviationQuery,
                    _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
                    .ToList<DeviationVM>()
                    .FirstOrDefault();

                if (deviationData != null)
                {
                    var title = deviationData.DEVIATION_NO + "( " + deviationData.TITLE_OF_DEVIATION + ")";

                    // Get user details for email
                    var user = await _userService.FindAsync(Convert.ToInt32(investigator.INVESTIGATE_BY));

                    if (user?.EMAIL != null)
                    {
                        // Send email
                        EmailConfiguration email = new EmailConfiguration
                        {
                            ToEmail = user.EMAIL,
                            Subject = "Reinvestigation of CAPA is required for new Deviation: " + title,
                            Body = MailContent.DV_CAPA_REJECTED_QA(title)
                        };

                        try
                        {
                            await _emailService.SendEmailAsync(email);
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(ex);
                            throw new Exception("Cannot send mail", ex);
                        }

                        // Send notification
                        NOTIFICATION noti = new()
                        {
                            Viewers = new List<string> { investigator.INVESTIGATE_BY.ToString() },
                            NOTIFICATION_POLICY_ID = 1,
                            NOTIFICATION_TITLE = "Reinvestigation of CAPA is required for new Deviation",
                            NOTIFICATION_BODY = "Please Reinvestigate CAPA for new Deviation Number: " + model.DEVIATION_NO,
                            NOTIFICATION_DATE = DateTime.Now,
                            LINK = "/Deviation/InvestigationCapa/Index",
                            COMPANY_ID = 1,
                            UNIT_ID = 1,
                            USER_ID = Convert.ToInt32(investigator.INVESTIGATE_BY),
                            STATUS = Status.Active
                        };

                        try
                        {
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
            }
        }

        public async Task<string> GetFilteredReview(ReportParams model, int userId)
        {
            var query = @"SELECT B.ID,
                      A.DEVIATION_NO,
                      B.IS_SUBMIT,
                      FN_EMPLOYEE_NAME(A.RAISE_BY) RAISE_BY,
                      A.OCCURRENCE_DATE,
                      A.DEPARTMENT,
                      A.FACTORY,
                      A.TITLE_OF_DEVIATION,
                      A.CLASSIFICATION
                 FROM DV_RAISE A, DV_QUALITY_APPROVAL B
                 WHERE A.DEVIATION_NO = B.DEVIATION_NO
                 AND B.APPROVED_BY = :userId";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC(A.OCCURRENCE_DATE) >= TO_DATE('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC(A.OCCURRENCE_DATE) <= TO_DATE('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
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