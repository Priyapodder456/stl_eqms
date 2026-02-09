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
    public class InvestigationCapaService : BaseService<DV_INVESTIGATION>, IInvestigationCapaService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<DV_INVESTIGATION> _repository;
        private readonly INotificationConfigurationService _notificationConfigureService;
        private readonly IBaseService<USER_INFO> _userService;

        public InvestigationCapaService(IUnitOfWork unitOfWork,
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
            _repository = _unitOfWork.Repository<DV_INVESTIGATION>();
            _notificationConfigureService = notificationConfigureService;
        }

        public async Task<string> GetDeviationList(string userId)
        {
            var query = @"SELECT A.DEVIATION_NO,
                            A.TITLE_OF_DEVIATION,
                            A.CLASSIFICATION,
                            A.DESCRIPTION,
                            A.OCCURRENCE_DATE,
                            A.RAISED_DATE,
                            A.DEVIATION_TYPE,
                            A.FACTORY,
                            A.DEPARTMENT,
                            A.PRODUCT_CODE,
                            A.QUANTITY,
                            A.BATCH_NO,
                            A.MFG_DATE,
                            A.EXP_DATE,
                            A.MANUFACTURED_BY,
                            A.UNIT,
                            A.IMMEDIATE_ACTION,
                            A.ASSIGNED_TO,
                            A.IS_SUBMIT,
                            A.SUPPLIER,
                            A.CONTRACT_MANUFACTURER,
                            FN_USER_NAME(A.RAISE_BY) AS RAISE_BY_NAME,
                            A.RAISE_BY,
                     C.INVESTIGATOR_TYPE
                FROM DV_RAISE A, DV_INITIAL_ASSESSMENT B, DV_INVESTIGATION_TEAM C
               WHERE     A.DEVIATION_NO = B.DEVIATION_NO
                     AND B.DEVIATION_NO = C.DEVIATION_NO
                     AND B.IS_SUBMIT = 'Y'
                     AND C.USER_ID = :param1
                     AND A.DEVIATION_NO NOT IN (SELECT C.DEVIATION_NO
                                                  FROM DV_INVESTIGATION C
                                                 WHERE C.IS_SUBMIT = 'Y')
            ORDER BY A.DEVIATION_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                        _commonService.AddParameter(new string[] { userId })));
        }

        public async Task<string> GetReviewData(string deviationNo, string userId)
        {
            var query = @"SELECT A.ID,
                           A.DEVIATION_NO,
                           FN_USER_NAME(B.RAISE_BY) RAISE_BY_NAME,
                           A.INVESTIGATION_DETAILS,
                           A.INVESTIGATE_BY,
                           FN_USER_NAME(A.INVESTIGATE_BY) INVESTIGATOR_NAME,
                           A.INVESTIGATION_DATE,
                           TO_CHAR(A.INVESTIGATION_DATE, 'DD/MM/YYYY') INVESTIGATION_DATE_VW,
                           A.INVESTIGATION_FINDINGS,
                           A.QUALITY_APPROVER_ID,
                           FN_USER_NAME(A.QUALITY_APPROVER_ID) QUALITY_APPROVER_NAME,
                           A.RISK_ASSESSMENT,
                           A.ROOT_CAUSE_ANALYSIS,
                           A.ENTRY_DATE,
                           C.INVESTIGATOR_TYPE,
                           A.IS_SUBMIT
                        FROM DV_INVESTIGATION A, DV_RAISE B, DV_INVESTIGATION_TEAM C
                                WHERE A.DEVIATION_NO = B.DEVIATION_NO
                                AND A.DEVIATION_NO = :param1
                                AND A.DEVIATION_NO = C.DEVIATION_NO
                                AND C.USER_ID = :param2";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo, userId })));
        }

        public async Task<string> GetInvestigationDetails(string deviationNo)
        {
            var query = @"SELECT A.ID,
                           A.DEVIATION_NO,
                           FN_USER_NAME(B.RAISE_BY) RAISE_BY_NAME,
                           A.INVESTIGATION_DETAILS,
                           A.INVESTIGATE_BY,
                           FN_USER_NAME(A.INVESTIGATE_BY) INVESTIGATOR_NAME,
                           A.INVESTIGATION_DATE,
                           TO_CHAR(A.INVESTIGATION_DATE, 'DD/MM/YYYY') INVESTIGATION_DATE_VW,
                           A.INVESTIGATION_FINDINGS,
                           A.QUALITY_APPROVER_ID,
                           FN_USER_NAME(A.QUALITY_APPROVER_ID) QUALITY_APPROVER_NAME,
                           A.RISK_ASSESSMENT,
                           A.ROOT_CAUSE_ANALYSIS,
                           A.ENTRY_DATE,
                           C.INVESTIGATOR_TYPE,
                           A.IS_SUBMIT
                        FROM DV_INVESTIGATION A, DV_RAISE B, DV_INVESTIGATION_TEAM C
                                WHERE A.DEVIATION_NO = B.DEVIATION_NO
                                AND A.DEVIATION_NO = :param1
                                AND A.DEVIATION_NO = C.DEVIATION_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
        }

        public async Task<string> GetPartialData(string deviationNo)
        {
            var query = @"SELECT A.ID,
                           A.DEVIATION_NO,
                           FN_USER_NAME(B.RAISE_BY) RAISE_BY_NAME,
                           A.INVESTIGATION_DETAILS,
                           A.INVESTIGATE_BY,
                           FN_USER_NAME(A.INVESTIGATE_BY) INVESTIGATOR_NAME,
                           A.INVESTIGATION_DATE,
                           TO_CHAR(A.INVESTIGATION_DATE, 'DD/MM/YYYY') INVESTIGATION_DATE_VW,
                           A.INVESTIGATION_FINDINGS,
                           A.QUALITY_APPROVER_ID,
                           FN_USER_NAME(A.QUALITY_APPROVER_ID) QUALITY_APPROVER_NAME,
                           A.RISK_ASSESSMENT,
                           A.ROOT_CAUSE_ANALYSIS,
                           A.ENTRY_DATE,
                           C.INVESTIGATOR_TYPE,
                           A.IS_SUBMIT
                        FROM DV_INVESTIGATION A, DV_RAISE B, DV_INVESTIGATION_TEAM C
                                WHERE A.DEVIATION_NO = B.DEVIATION_NO
                                AND A.DEVIATION_NO = :param1
                                AND A.DEVIATION_NO = C.DEVIATION_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { deviationNo })));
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

        public async Task<string> GetCapa(string id)
        {
            var query = @"SELECT ROWNUM ROW_NO,
                   ID,
                   DEVIATION_NO,
                   INVESTIGATION_ID,
                   ACTION,
                   RESPONSIBILITY,
                   FN_EMPLOYEE_NAME(RESPONSIBILITY) RESPONSIBILITY_NAME,
                   TO_CHAR(TARGET_DATE, 'DD/MM/YYYY') TARGET_DATE,
                   TYPE,
                   STATUS,
                   TO_CHAR(COMPLETION_DATE, 'DD/MM/YYYY') CLOSER_DATE,
                   REMARKS
              FROM DV_CAPA_PLAN
             WHERE INVESTIGATION_ID = :param1
             ORDER BY TYPE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { id })));
        }

        public async Task Add(DV_INVESTIGATION model)
        {
            model.ID = _commonService.GetLastId("DV_INVESTIGATION", "ID") + 1;
            var capaId = GetLastId("DV_CAPA_PLAN", "ID");
            foreach (var item in model.DV_CAPA_PLANs)
            {
                item.ID = ++capaId;
                item.INVESTIGATION_ID = model.ID;
                item.DEVIATION_NO = model.DEVIATION_NO;
            }
            var approvalId = GetLastId("DV_FUNCTIONAL_APPROVER", "ID");
            foreach (var item in model.DV_FUNCTIONAL_APPROVERs)
            {
                item.ID = ++approvalId;
                item.DEVIATION_NO = model.DEVIATION_NO;
                item.INVESTIGATION_ID = model.ID;
            }

            _repository.Add(model);
            if (model.ATTACHMENTs.Count > 0)
                _unitOfWork.Repository<DV_ATTACHMENT>().AddRange(model.ATTACHMENTs);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(DV_INVESTIGATION model)
        {
            //attachment
            _unitOfWork.Repository<DV_ATTACHMENT>().AddRange(model.ATTACHMENTs);

            //approval
            var repo = _unitOfWork.Repository<DV_FUNCTIONAL_APPROVER>();

            var garbage = await repo.Get(e => e.DEVIATION_NO == model.DEVIATION_NO
                && e.INVESTIGATION_ID == model.ID).ToListAsync();
            repo.RemoveRange(garbage);

            var approvalId = GetLastId("DV_FUNCTIONAL_APPROVER", "ID");
            foreach (var item in model.DV_FUNCTIONAL_APPROVERs)
            {
                item.ID = ++approvalId;
                item.DEVIATION_NO = model.DEVIATION_NO;
                item.INVESTIGATION_ID = model.ID;
                item.APPROVER_ID = item.APPROVER_ID;
            }

            repo.AddRange(model.DV_FUNCTIONAL_APPROVERs.ToList());
            //ca_pa
            var capaRepo = _unitOfWork.Repository<DV_CAPA_PLAN>();
            var capaId = GetLastId("DV_CAPA_PLAN", "ID");

            foreach (var item in model.DV_CAPA_PLANs)
            {
                if (item.ID == 0)
                {
                    item.ID = ++capaId;
                    item.DEVIATION_NO = model.DEVIATION_NO;
                    item.INVESTIGATION_ID = model.ID;
                    capaRepo.Add(item);
                }
                else
                {
                    var capa = await capaRepo.Get(e => e.ID == item.ID)
                        .FirstOrDefaultAsync();

                    capa.ACTION = item.ACTION;
                    capa.RESPONSIBILITY = item.RESPONSIBILITY;
                    capa.TARGET_DATE = item.TARGET_DATE;
                    capaRepo.Edit(capa);
                }
            }

            var capaGarbage = (await capaRepo.Get(e => e.DEVIATION_NO == model.DEVIATION_NO
                        && e.INVESTIGATION_ID == model.ID)
                    .ToListAsync()).Where(e => !model.DV_CAPA_PLANs.Any(p => p.ID == e.ID)).ToList();

            capaRepo.RemoveRange(capaGarbage);

            //investigation
            model.ENTRY_DATE = base.Get().Where(e => e.ID == model.ID)
                .Select(e => e.ENTRY_DATE).FirstOrDefault();

            _unitOfWork.Repository<DV_INVESTIGATION>().Edit(model);

            // if it's come for further investigation then the old review_investigation needs to be open for edit.
            // that's why old_review_investigation.is_submit shoud be "n" to make it draft.

            var oldItems = await _unitOfWork.Repository<DV_FUNCTIONAL_APPROVAL>().Get()
                .Where(e => e.DEVIATION_NO == model.DEVIATION_NO)
                .ToListAsync();

            if (oldItems != null)
            {
                foreach (var item in oldItems)
                {
                    item.IS_SUBMIT = "N";
                }
                _unitOfWork.Repository<DV_FUNCTIONAL_APPROVAL>().UpdateRange(oldItems);
            }

            await _unitOfWork.SaveChangesAsync();

            if (model.IS_SUBMIT == "Y") await SendMailAndNotification(model);
        }

        public async Task SendMailAndNotification(DV_INVESTIGATION model)
        {
            // Separate the user IDs for different groups
            var functionalApproverIds = model.DV_FUNCTIONAL_APPROVERs
                .Select(e => e.APPROVER_ID)
                //.Where(id => id.HasValue)
                .ToList();

            /*var capaPlanResponsibleIds = model.DV_CAPA_PLANs
                .Select(e => e.RESPONSIBILITY)
                .Where(id => id.HasValue)
                .ToList();

            var qualityApproverIds = model.QUALITY_APPROVER_ID.HasValue
                ? new List<int?> { model.QUALITY_APPROVER_ID.Value }
                : new List<int?>();*/

            // Combine all user groups
            /*var allUserIds = functionalApproverIds
                .Concat(capaPlanResponsibleIds)
                .Concat(qualityApproverIds)
                .ToList();*/

            if (functionalApproverIds.Count > 0)
            {
                // Fetch deviation details
                var query = @"SELECT DEVIATION_NO, TITLE_OF_DEVIATION
                      FROM DV_RAISE WHERE DEVIATION_NO = :param1";
                var data = (await _commonService.GetDataTableAsyn(query,
                    _commonService.AddParameter(new string[] { model.DEVIATION_NO })))
                    .ToList<DeviationVM>()
                    .FirstOrDefault();

                if (data != null)
                {
                    var deviationTitle = data.DEVIATION_NO + "( " + data.TITLE_OF_DEVIATION + ")";

                    // Process Functional Approvers
                    if (functionalApproverIds.Any())
                    {
                        await SendNotificationToGroup(
                            functionalApproverIds,
                            deviationTitle,
                            "Please provide function approval for Deviation",
                            "Function approval is required",
                            "/Deviation/CapaFunctionalApproval/Index",
                            MailContent.DV_Func_Approval,
                             $"Function approval is required for Deviation: {deviationTitle}" 
                        );
                    }

                    // Process CAPA Plan Responsible Persons
                  /*  if (capaPlanResponsibleIds.Any())
                    {
                        await SendNotificationToGroup(
                            capaPlanResponsibleIds,
                            deviationTitle,
                            "Please complete CAPA Investigation for Deviation",
                            "CAPA Investigation is Required",
                            "/Deviation/InvestigationCapa/Index",
                            MailContent.CapaInvestigation,
                             $"CAPA Investigation is Required for Deviation: {deviationTitle}" 
                        );
                    }

                    // Process Quality Approver
                    if (qualityApproverIds.Any())
                    {
                        await SendNotificationToGroup(
                            qualityApproverIds,
                            deviationTitle,
                            "Please provide quality approval for Deviation",
                            "Quality approval is required",
                            "/Deviation/CapaQualityApproval/Index",
                            MailContent.DV_Qua_Approval,
                             $"Quality approval is required for Deviation: {deviationTitle}" 
                        );
                    }*/
                }
            }
        }

        private async Task SendNotificationToGroup( List<int> userIds,string deviationTitle,string notificationTitle,string notificationBody,string link,Func<string, string> mailContentMethod, string emailSubject){
            EmailConfiguration email = new EmailConfiguration
            {
                Subject = emailSubject,
                ToEmail = ""
            };

            NOTIFICATION noti = new NOTIFICATION
            {
                Viewers = new List<string>(),
                NOTIFICATION_POLICY_ID = 1,
                NOTIFICATION_TITLE = notificationTitle,
                NOTIFICATION_BODY = notificationBody,
                NOTIFICATION_DATE = DateTime.Now,
                LINK = link,
                COMPANY_ID = 1,
                UNIT_ID = 1,
                STATUS = Status.Active
            };

            foreach (var userId in userIds)
            {
                if (userId > 0)
                {
                    var user = await _userService.FindAsync((int)userId);
                    if (user?.EMAIL != null)
                    {
                        email.ToEmail += user.EMAIL + ";";
                        noti.Viewers.Add(userId.ToString());
                    }
                }
            }

            if (!string.IsNullOrEmpty(email.ToEmail))
            {
                email.ToEmail = email.ToEmail.TrimEnd(';');

                // Use the passed mail content method
                email.Body = mailContentMethod(deviationTitle);

                try
                {
                    await _emailService.SendEmailAsync(email);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    throw new Exception("Cannot send mail", ex);
                }

                try
                {
                    var newUsers = await _notificationService.AddOrUpdateNotification(noti);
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

        public async Task<string> GetFilteredReview(ReportParams model, int userId)
        {
            var query = @"SELECT B.ID,
                           A.DEVIATION_NO,
                           B.IS_SUBMIT,
                           FN_USER_NAME(A.RAISE_BY) RAISE_BY_NAME,
                           A.OCCURRENCE_DATE,
                           A.FACTORY,
                           A.TITLE_OF_DEVIATION,
                           A.CLASSIFICATION
                      FROM DV_RAISE A,DV_INVESTIGATION B
                      WHERE A.DEVIATION_NO = B.DEVIATION_NO
                      AND B.INVESTIGATE_BY = :userId";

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