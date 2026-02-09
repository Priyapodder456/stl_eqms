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
    public class CapaFunctionalApprovalService : BaseService<DV_FUNCTIONAL_APPROVAL>, ICapaFunctionalApprovalService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly IBaseService<USER_INFO> _userService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<DV_HOP_REVIEW> _repository;
        private readonly INotificationConfigurationService _notificationConfigureService;

        public CapaFunctionalApprovalService(IUnitOfWork unitOfWork, ICommonServices commonService,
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

        public async Task<string> GetDeviationList(int userId)
        {
            var query = @"SELECT DISTINCT
                            A.INVESTIGATION_DATE,
                            B.DEVIATION_NO,
                            C.TITLE_OF_DEVIATION,
                            B.APPROVER_ID AS APPROVED_BY,
                            FN_USER_NAME(C.RAISE_BY) RAISE_BY_NAME,
                            UI.USER_NAME AS APPROVER_NAME,
                            C.ID,
                            C.DEVIATION_NO,
                            C.RAISE_BY,
                            C.TITLE_OF_DEVIATION,
                            C.CLASSIFICATION,
                            C.DESCRIPTION,
                            C.OCCURRENCE_DATE,
                            C.RAISED_DATE,
                            C.DEVIATION_TYPE,
                            C.FACTORY,
                            C.DEPARTMENT,
                            C.PRODUCT_CODE,
                            C.QUANTITY,
                            C.BATCH_NO,
                            C.MFG_DATE,
                            C.EXP_DATE,
                            C.MANUFACTURED_BY,
                            C.UNIT,
                            C.IMMEDIATE_ACTION,
                            C.ASSIGNED_TO,
                            C.IS_SUBMIT,
                            C.SUPPLIER,
                            C.CONTRACT_MANUFACTURER
                        FROM
                            DV_INVESTIGATION A
                            JOIN DV_FUNCTIONAL_APPROVER B ON A.DEVIATION_NO = B.DEVIATION_NO
                            JOIN USER_INFO UI ON B.APPROVER_ID = UI.USER_ID
                            JOIN DV_RAISE C ON A.DEVIATION_NO = C.DEVIATION_NO
                        WHERE
                            A.IS_SUBMIT = 'Y'
                            AND B.APPROVER_ID = :UserId
                            AND B.DEVIATION_NO NOT IN (
                                SELECT C.DEVIATION_NO
                                FROM DV_FUNCTIONAL_APPROVAL C
                                WHERE C.IS_SUBMIT = 'Y'
                                AND C.APPROVED_BY = :UserId
                            )
                        ORDER BY
                            A.INVESTIGATION_DATE DESC";

            var parameters = new Dictionary<string, string> { { ":UserId", userId.ToString() } };

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, parameters));
        }

        public async Task<string> GetReviewData(string deviationNo, int userId)
        {
            var query = @"SELECT A.ID,
                   A.DEVIATION_NO,
                   A.COMMENTS,
                   A.STATUS,
                   A.APPROVED_BY,
                   A.APPROVE_DATE,
                   TO_CHAR(A.APPROVE_DATE, 'DD/MM/YYYY') APPROVE_DATE_VW,
                   FN_USER_NAME(B.RAISE_BY) AS RAISE_BY_NAME,
                   A.IS_SUBMIT
                FROM DV_FUNCTIONAL_APPROVAL A
                JOIN DV_RAISE B ON A.DEVIATION_NO = B.DEVIATION_NO
                WHERE A.DEVIATION_NO = :param1
                AND A.APPROVED_BY = :param2";

            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo, userId.ToString() }))
            );
        }

        public async Task<string> GetFunctionalDetails(string deviationNo)
        {
            var query = @"SELECT A.ID,
                   A.DEVIATION_NO,
                   A.COMMENTS,
                   A.STATUS,
                   A.APPROVED_BY,
                   FN_USER_NAME (A.APPROVED_BY) AS APPROVED_BY_NAME,
                   A.APPROVE_DATE,
                   TO_CHAR(A.APPROVE_DATE, 'DD/MM/YYYY') APPROVE_DATE_VW,
                   FN_USER_NAME(B.RAISE_BY) AS RAISE_BY_NAME,
                   A.IS_SUBMIT
                FROM DV_FUNCTIONAL_APPROVAL A
                JOIN DV_RAISE B ON A.DEVIATION_NO = B.DEVIATION_NO
                WHERE A.DEVIATION_NO = :param1";

            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo}))
            );
        }

        public async Task<string> GetDeviationRaiser()
        {
            var query = @"SELECT RAISE_BY
                          FROM  DV_RAISE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task Add(DV_FUNCTIONAL_APPROVAL model)
        {
            var crId = GetLastId("DV_FUNCTIONAL_APPROVAL", "ID");
            model.ID = ++crId;

            _unitOfWork.Repository<DV_FUNCTIONAL_APPROVAL>().Add(model);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ICollection<string>> Update(DV_FUNCTIONAL_APPROVAL model)
        {
            model.APPROVE_DATE = DateTime.Now;
            var oldData = await _unitOfWork.Repository<DV_FUNCTIONAL_APPROVAL>()
            .Get(e => e.ID == model.ID)
            .AsNoTracking()
            .FirstOrDefaultAsync();

            if (oldData == null)
            {
                throw new Exception("Not Found!");
            }

            _unitOfWork.Repository<DV_FUNCTIONAL_APPROVAL>().Edit(model);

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
                    var qaApproval = await _unitOfWork.Repository<DV_QUALITY_APPROVAL>()
                        .Get(e => e.DEVIATION_NO == model.DEVIATION_NO && e.IS_SUBMIT == "Y")
                        .FirstOrDefaultAsync();

                    if (qaApproval != null)
                    {
                        qaApproval.IS_SUBMIT = "N";
                        _unitOfWork.Repository<DV_QUALITY_APPROVAL>().Edit(qaApproval);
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

        public async Task SendMailAndNotification(DV_FUNCTIONAL_APPROVAL model)
        {
            // Get investigator ID from investigation table
            var investigatorQuery = @"SELECT QUALITY_APPROVER_ID
                            FROM DV_INVESTIGATION
                            WHERE DEVIATION_NO = :param1";

            var investigator = (await _commonService.GetDataTableAsyn(investigatorQuery,
                _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
                .ToList<DV_INVESTIGATION>()
                .FirstOrDefault();

            if (investigator?.QUALITY_APPROVER_ID != null)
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
                    var user = await _userService.FindAsync(Convert.ToInt32(investigator.QUALITY_APPROVER_ID));

                    if (user?.EMAIL != null)
                    {
                        // Send email
                        EmailConfiguration email = new EmailConfiguration
                        {
                            ToEmail = user.EMAIL,
                            Subject = "QA Approval is required for new Deviation: " + title,
                            Body = MailContent.DV_Functional_Approval(title)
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
                            Viewers = new List<string> { investigator.QUALITY_APPROVER_ID.ToString() },
                            NOTIFICATION_POLICY_ID = 1,
                            NOTIFICATION_TITLE = "QA Approval Required for new deviation",
                            NOTIFICATION_BODY = "Please provide QA Approval for new Deviation Number: " + model.DEVIATION_NO,
                            NOTIFICATION_DATE = DateTime.Now,
                            LINK = "/Deviation/CapaQualityApproval/Index",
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

        public async Task SendMailAndNotificationRej(DV_FUNCTIONAL_APPROVAL model)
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
                            Body = MailContent.DV_CAPA_REJECTED_Func(title)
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
                 FROM DV_RAISE A, DV_FUNCTIONAL_APPROVAL B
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