using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Repository.Interface;
using EQMS.Repository.UnitOfWork;
using EQMS.Service.Interface;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Service.Interface.Security;
using EQMS.Utility;
using EQMS.Utility.Static;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto;

namespace EQMS.Service.Implementation.ChangeControl
{
    public class ChangePlanService : BaseService<CC_CHANGE_PLAN>, IChangePlanService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;
        public ChangePlanService(IUnitOfWork unitOfWork, ICommonServices commonService, IEmailService emailService, IBaseService<USER_INFO> userService, INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<string> GetCCNumbers(string userId)
        {
            var query = @"SELECT A.CC_RAISE_NO,
                   A.CC_TITLE,
                   TO_CHAR (A.CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE,
                   CAME_FROM
              FROM CC_RAISE A,
                   (SELECT DISTINCT A.CC_RAISE_NO, 'Impact Assessment' CAME_FROM
                      FROM CC_REVIEW A,
                           CC_IMPACT_ASSESSMENT B,
                           CC_REVIEW_IMPACT_ASSESSOR C
                     WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND A.CC_RAISE_NO = C.CC_RAISE_NO
                           AND B.IS_SUBMIT = 'Y'
                           AND A.IS_SUBMIT = 'Y'
                           AND A.COORDINATOR_ID = :param1
                           AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                       FROM CC_CHANGE_PLAN)
                           AND (SELECT COUNT (*)
                                  FROM CC_REVIEW_IMPACT_ASSESSOR
                                 WHERE CC_RAISE_NO = A.CC_RAISE_NO) =
                                  (SELECT COUNT (*)
                                     FROM CC_IMPACT_ASSESSMENT
                                    WHERE CC_RAISE_NO = A.CC_RAISE_NO AND IS_SUBMIT = 'Y')
                    UNION
                    SELECT A.CC_RAISE_NO, A.CAME_FROM
                      FROM CC_CHANGE_PLAN A, CC_REVIEW B
                     WHERE     A.IS_SUBMIT = 'N'
                           AND A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND B.COORDINATOR_ID = :param2
                           AND A.CC_RAISE_NO IN (SELECT CC_RAISE_NO
                                                   FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                                  WHERE IS_SUBMIT = 'Y')) B
             WHERE A.CC_RAISE_NO = B.CC_RAISE_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId, userId })));
        }

        public async Task<string> GetFilteredList(ReportParams model)
        {
            var query = @"SELECT C.CHANGE_PLAN_ID,
                   TO_CHAR(A.CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE,
                   A.CC_RAISE_NO,
                   A.CC_TITLE,
                   A.NATURE_OF_CHANGE,
                   PRODUCT,
                   TO_CHAR (C.ACTION_COMPLETION_DATE, 'DD/MM/YYYY') AS ACTION_COMPLETION_DATE_VW,
                   C.IS_SUBMIT,
                   C.RISK_ASSESSMENT_COMMENT,
                   C.QUALITY_APPROVER_ID
              FROM CC_RAISE A, CC_CHANGE_PLAN C
              WHERE
                    A.CC_RAISE_NO = C.CC_RAISE_NO
                   AND C.PLANNED_BY = :param1";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (C.CHANGE_PLAN_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (C.CHANGE_PLAN_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            //if (model.BRAND_ID != null && model.BRAND_ID != 0)
            //{
            //    query += " AND B.BRAND_ID = '" + model.BRAND_ID + "'";
            //}

            //if (!string.IsNullOrWhiteSpace(model.PRODUCT_CODE))
            //{
            //    query += " AND A.PRODUCT_CODE = '" + model.PRODUCT_CODE + "'";
            //}

            if (!string.IsNullOrWhiteSpace(model.NATURE_OF_COMPLAINT_CODE))
            {
                query += " AND A.NATURE_OF_CHANGE = '" + model.NATURE_OF_CHANGE + "'";
            }
            if (!string.IsNullOrWhiteSpace(model.SUBMIT_STATUS))
            {
                query += " AND C.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY CC_RAISE_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { model.USER_ID })));
        }

        public async Task<string> GetFuncApprover(string ccRaiseNo)
        {
            var query = @"SELECT  CHANGE_PLAN_ID,
                        FUNCTIONAL_APPROVER_ID USER_ID,
                        FN_EMPLOYEE_DESIGNATION (FUNCTIONAL_APPROVER_ID) DESIGNATION ,   
                        UPDATED_BY, 
                        UPDATED_DATE
                        FROM CC_CHANGE_PLAN_FUNC_APPROVER
                        WHERE CC_RAISE_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { ccRaiseNo })));
        }

        public async Task<string> GetActionSummery(string ccRaiseNo)
        {
            var query = @"SELECT CHANGE_PLAN_ID,
                   CC_RAISE_NO,
                   ACTION, 
                   RESPONSIBILITY, 
                   TO_CHAR(TARGET_DATE, 'DD/MM/YYYY') AS TARGET_DATE,
                   UPDATED_BY
              FROM CC_CHANGE_PLAN_ACTION_SUMMARY
             WHERE CC_RAISE_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { ccRaiseNo })));
        }

        public async Task Add(CC_CHANGE_PLAN model)
        {
            model.CHANGE_PLAN_ID = GetLastId("CC_CHANGE_PLAN", "CHANGE_PLAN_ID") + 1;

            if (model.CC_ATTACHMENTs?.Count > 0)
            {
                _unitOfWork.Repository<CC_ATTACHMENT>().AddRange(model.CC_ATTACHMENTs);
            }

            //investigator team
            var Id = GetLastId("CC_CHANGE_PLAN_FUNC_APPROVER", "ID");

            var SummaryId = GetLastId("CC_CHANGE_PLAN_ACTION_SUMMARY", "ID");

            //var userName = User.GetUserName();CC_CHANGE_PLAN_FUNC_APPROVER CC_CHANGE_PLAN_FUNC_APPROVERCC_RAISE_NONavigations
            foreach (var impact in model.CC_CHANGE_PLAN_FUNC_APPROVERs)
            {
                impact.ID = ++Id;
                impact.ENTRY_DATE = DateTime.Now;
                impact.CC_RAISE_NO = model.CC_RAISE_NO;
                impact.CHANGE_PLAN_ID = model.CHANGE_PLAN_ID;
                impact.ENTERED_DATE = DateTime.Now;
                impact.ENTERED_BY = model.ENTERED_BY;
                impact.ENTERED_TERMINAL = model.ENTERED_TERMINAL;
            }

            //_unitOfWork.Repository<CC_CHANGE_PLAN_FUNC_APPROVER>().AddRange(model.CC_CHANGE_PLAN_FUNC_APPROVERs.ToList());

            foreach (var summary in model.CC_CHANGE_PLAN_ACTION_SUMMARies)
            {
                summary.ID = ++SummaryId;
                summary.CC_RAISE_NO = model.CC_RAISE_NO;
                summary.CHANGE_PLAN_ID = model.CHANGE_PLAN_ID;
                summary.ENTERED_BY = model.ENTERED_BY.ToString();
                summary.ENTERED_DATE = DateTime.Now;
                summary.ENTERED_TERMINAL = model.ENTERED_TERMINAL;
            }

            //_unitOfWork.Repository<CC_CHANGE_PLAN_ACTION_SUMMARY>().AddRange(model.CC_CHANGE_PLAN_ACTION_SUMMARies.ToList());

            _unitOfWork.Repository<CC_CHANGE_PLAN>()
               .Add(model);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(CC_CHANGE_PLAN model)
        {
            CC_CHANGE_PLAN oldChangePlan = (await _commonService.GetDataTableAsyn(@"SELECT * FROM CC_CHANGE_PLAN WHERE CHANGE_PLAN_ID = :param1",
                _commonService.AddParameter(new string[] { model.CHANGE_PLAN_ID.ToString() })))
               .ToList<CC_CHANGE_PLAN>()
               .FirstOrDefault() ?? throw new Exception("Not Found!");

            model.ENTERED_BY = oldChangePlan.ENTERED_BY;
            model.ENTERED_DATE = oldChangePlan.ENTERED_DATE;
            model.ENTERED_TERMINAL = oldChangePlan.ENTERED_TERMINAL;
            model.CAME_FROM = oldChangePlan.CAME_FROM;

            if (model.CC_ATTACHMENTs?.Count > 0)
            {
                _unitOfWork.Repository<CC_ATTACHMENT>().AddRange(model.CC_ATTACHMENTs);
            }

            //update functional approver

            var funcRepo = _unitOfWork.Repository<CC_CHANGE_PLAN_FUNC_APPROVER>();

            var oldFuncApprover = await funcRepo.Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO
                && e.CHANGE_PLAN_ID == model.CHANGE_PLAN_ID).ToListAsync();

            funcRepo.RemoveRange(oldFuncApprover.ToList());


            var FuncapprovalId = GetLastId("CC_CHANGE_PLAN_FUNC_APPROVER", "ID");

            foreach (var item in model.CC_CHANGE_PLAN_FUNC_APPROVERs)
            {
                if (item.ID == 0)
                {
                    item.ID = ++FuncapprovalId;
                    item.CC_RAISE_NO = model.CC_RAISE_NO;
                    item.CHANGE_PLAN_ID = model.CHANGE_PLAN_ID;
                    item.ENTERED_BY = model.ENTERED_BY;
                    item.ENTRY_DATE = DateTime.Now;
                    item.ENTERED_TERMINAL = model.UPDATED_TERMINAL;
                }
            }

            funcRepo.AddRange(model.CC_CHANGE_PLAN_FUNC_APPROVERs.ToList());

            var summaryRepo = _unitOfWork.Repository<CC_CHANGE_PLAN_ACTION_SUMMARY>();

            var olds = await summaryRepo.Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO
                && e.CHANGE_PLAN_ID == model.CHANGE_PLAN_ID).ToListAsync();
            summaryRepo.RemoveRange(olds);

            var approvalId = GetLastId("CC_CHANGE_PLAN_ACTION_SUMMARY", "ID");
            foreach (var item in model.CC_CHANGE_PLAN_ACTION_SUMMARies)
            {
                item.ID = ++approvalId;
                item.CC_RAISE_NO = model.CC_RAISE_NO;
                item.CHANGE_PLAN_ID = model.CHANGE_PLAN_ID;
                item.ENTERED_BY = model.ENTERED_BY.ToString();
                item.ENTERED_DATE = model.ENTERED_DATE;
                item.ENTERED_TERMINAL = model.ENTERED_TERMINAL;
            }

            summaryRepo.AddRange(model.CC_CHANGE_PLAN_ACTION_SUMMARies.ToList());
            model.CC_CHANGE_PLAN_ACTION_SUMMARies = null;


            if (model.IS_SUBMIT == "Y")
            {
                var approvals = await _unitOfWork.Repository<CC_CHANGE_PLAN_FUNC_APPROVAL>().Get()
                    .Where(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .ToListAsync();
                foreach (var approval in approvals)
                {
                    if (approval != null)
                    {
                        approval.IS_SUBMIT = "N";
                    }
                }
                if (approvals.Count > 0)
                {
                    _unitOfWork.Repository<CC_CHANGE_PLAN_FUNC_APPROVAL>().UpdateRange(approvals);
                }

                await SendMailAndNotification(model);
            }

            _unitOfWork.Repository<CC_CHANGE_PLAN>().Edit(model);

            await _unitOfWork.SaveChangesAsync();
        }

        private async Task SendMailAndNotification(CC_CHANGE_PLAN model)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();
            email.ToEmail = "";

            foreach (var item in model.CC_CHANGE_PLAN_FUNC_APPROVERs)
            {
                var user = await _userService.FindAsync((int)item.FUNCTIONAL_APPROVER_ID);
                email.ToEmail += user?.EMAIL + ";";

                noti.Viewers.Add(user?.USER_ID.ToString());
            }


            var sub = "Need functional approval for a change plan: " + model.CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_ChangePlanCompleteBody(model.CC_RAISE_NO);
            await _emailService.SendEmailAsync(email);

            noti.NOTIFICATION_TITLE = sub;
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/FunctionalApproval/Index";
            noti.USER_ID = Convert.ToInt32(model.UPDATED_BY);

            try
            {
                await _notificationService.AddOrUpdateNotification(noti);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                throw new Exception("Cannot send Notification");
            }
        }

    }
}