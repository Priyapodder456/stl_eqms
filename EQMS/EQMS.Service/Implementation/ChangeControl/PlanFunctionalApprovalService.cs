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

namespace EQMS.Service.Implementation.ChangeControl
{
    public class PlanFunctionalApprovalService : BaseService<CC_CHANGE_PLAN_FUNC_APPROVAL>, IPlanFunctionalApprovalService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;
        public PlanFunctionalApprovalService(IUnitOfWork unitOfWork, ICommonServices commonService, IEmailService emailService, IBaseService<USER_INFO> userService, INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<string> GetPlanList(string userId)
        {
            var query = @"SELECT A.CC_RAISE_NO,
                   A.CC_TITLE,
                   TO_CHAR (A.CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE
              FROM CC_RAISE A,
                   (SELECT A.CC_RAISE_NO
                      FROM CC_CHANGE_PLAN A, CC_CHANGE_PLAN_FUNC_APPROVER B
                     WHERE     A.CHANGE_PLAN_ID = B.CHANGE_PLAN_ID
                           AND B.FUNCTIONAL_APPROVER_ID = :param1
                           AND A.IS_SUBMIT = 'Y'
                           AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                       FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                                      WHERE FUNCTIONAL_APPROVER_ID =
                                                               B.FUNCTIONAL_APPROVER_ID)
                    UNION
                    SELECT A.CC_RAISE_NO
                      FROM CC_CHANGE_PLAN_FUNC_APPROVAL A, CC_CHANGE_PLAN_FUNC_APPROVER B
                     WHERE     A.IS_SUBMIT = 'N'
                           AND A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND (   A.FUNCTIONAL_APPROVAL_STATUS =
                                      'Revise Impact Assessment'
                                OR A.FUNCTIONAL_APPROVAL_STATUS = 'Revise CC Plan'
                                OR A.CC_RAISE_NO IN (SELECT CC_RAISE_NO FROM CC_CHANGE_PLAN_APPROVAL WHERE IS_SUBMIT = 'Y'))
                           AND B.FUNCTIONAL_APPROVER_ID = :param2) B
             WHERE A.CC_RAISE_NO = B.CC_RAISE_NO";


            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId, userId })));
        }
        public async Task<string> GetChangePlan(string raiseCCNo)
        {
            var query = @"SELECT  A.CHANGE_PLAN_ID, 
                        TO_CHAR(A.CHANGE_PLAN_DATE, 'DD/MM/YYYY') CHANGE_PLAN_DATE, 
                        A.CC_RAISE_NO,
                        A.RISK_ASSESSMENT_COMMENT,
                        QUALITY_APPROVER_ID,
                        B.USER_ID,
                        B.USER_NAME,
                        TO_CHAR(ACTION_COMPLETION_DATE, 'DD/MM/YYYY') ACTION_COMPLETION_DATE,
                        IS_SUBMIT,
                        A.CAME_FROM
                        FROM
                            CC_CHANGE_PLAN A
                        JOIN
                            USER_INFO B ON A.QUALITY_APPROVER_ID = B.USER_ID
                        WHERE CC_RAISE_NO = :Param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo })));
        }

        public async Task<string> GetChangePlanSummaries(string raiseCCNo)
        {
            var query = @"SELECT ROWNUM ROW_NO,
                   ID,
                   CHANGE_PLAN_ID,
                   CC_RAISE_NO,
                   ACTION,
                   RESPONSIBILITY,
                   FN_EMPLOYEE_NAME (RESPONSIBILITY) RESPONSIBLE,
                   TO_CHAR(TARGET_DATE, 'DD/MM/YYYY') TARGET_DATE
              FROM CC_CHANGE_PLAN_ACTION_SUMMARY
             WHERE CC_RAISE_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo })));
        }

        public async Task Add(CC_CHANGE_PLAN_FUNC_APPROVAL model)
        {

            model.CHANGE_PLAN_FUC_APPROVAL_ID = GetLastId("CC_CHANGE_PLAN_FUNC_APPROVAL", "CHANGE_PLAN_FUC_APPROVAL_ID") + 1;


            _unitOfWork.Repository<CC_CHANGE_PLAN_FUNC_APPROVAL>()
                .Add(model);
            if (model.IS_SUBMIT == "Y" && model.FUNCTIONAL_APPROVAL_STATUS == "Revise CC Plan")
            {
                var planRepo = _unitOfWork.Repository<CC_CHANGE_PLAN>();
                var changePlan = await planRepo
                    .Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();

                changePlan.IS_SUBMIT = "N";
                planRepo.Edit(changePlan);
            }
            if (model.IS_SUBMIT == "Y" && model.FUNCTIONAL_APPROVAL_STATUS == "Revise Impact Assessment")
            {
                var impactAssessmentRepo = _unitOfWork.Repository<CC_IMPACT_ASSESSMENT>();

                // Retrieve all impact assessors with the given CC_RAISE_NO
                var impactAssessors = await impactAssessmentRepo
                    .Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .ToListAsync();

                // Update the status for each impact assessor
                foreach (var impactAssessor in impactAssessors)
                {
                    impactAssessor.IS_SUBMIT = "N";
                    impactAssessmentRepo.Edit(impactAssessor);
                }

                // Save changes to the database
                await _unitOfWork.SaveChangesAsync();
            }

            await _unitOfWork.SaveChangesAsync();
        }
        public async Task Update(CC_CHANGE_PLAN_FUNC_APPROVAL model)
        {
            CC_CHANGE_PLAN_FUNC_APPROVAL oldFuncPlan = (await _commonService
                .GetDataTableAsyn(@"SELECT *
                            FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                            WHERE CHANGE_PLAN_FUC_APPROVAL_ID = :param1",
                _commonService.AddParameter(new string[] { model.CHANGE_PLAN_FUC_APPROVAL_ID.ToString() })))
               .ToList<CC_CHANGE_PLAN_FUNC_APPROVAL>()
               .FirstOrDefault();

            model.ENTERED_BY = oldFuncPlan.ENTERED_BY;
            model.ENTERED_DATE = oldFuncPlan.ENTERED_DATE;
            model.ENTERED_TERMINAL = oldFuncPlan.ENTERED_TERMINAL;

            _unitOfWork.Repository<CC_CHANGE_PLAN_FUNC_APPROVAL>().Edit(model);

            if (model.IS_SUBMIT == "Y" && model.FUNCTIONAL_APPROVAL_STATUS == "Revise CC Plan")
            {
                var planRepo = _unitOfWork.Repository<CC_CHANGE_PLAN>();
                var changePlan = await planRepo
                    .Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();

                changePlan.IS_SUBMIT = "N";
                changePlan.CAME_FROM = "Change Plan Functional Approval";
                changePlan.UPDATED_DATE = DateTime.Now;
                changePlan.UPDATED_BY = model.UPDATED_BY;
                planRepo.Edit(changePlan);

                await SendMailAndNotificationToCCPlan(changePlan, (int)model.UPDATED_BY);
            }
            else if (model.IS_SUBMIT == "Y" && model.FUNCTIONAL_APPROVAL_STATUS == "Revise Impact Assessment")
            {
                var impactAssessmentRepo = _unitOfWork.Repository<CC_IMPACT_ASSESSMENT>();

                // Retrieve all impact assessors with the given CC_RAISE_NO
                var impactAssessments = await impactAssessmentRepo
                    .Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .ToListAsync();

                // Update the status for each impact assessor
                foreach (var impactAssessment in impactAssessments)
                {
                    impactAssessment.IS_SUBMIT = "N";
                    impactAssessment.CAME_FROM = "Functional Approval";
                    impactAssessmentRepo.Edit(impactAssessment);
                }
                await SendMailAndNotificationToImpactAccessors(impactAssessments, (int)model.UPDATED_BY);
            }
            else if (model.IS_SUBMIT == "Y" && model.FUNCTIONAL_APPROVAL_STATUS == "Approved")
            {
                var approvals = await _unitOfWork.Repository<CC_CHANGE_PLAN_APPROVAL>().Get()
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
                    _unitOfWork.Repository<CC_CHANGE_PLAN_APPROVAL>().UpdateRange(approvals);
                }

                var query = @"SELECT CASE (SELECT COUNT (*)
                                           FROM CC_CHANGE_PLAN_FUNC_APPROVER
                                          WHERE CC_RAISE_NO = :param1)
                                      WHEN (SELECT COUNT (*)+1
                                           FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                             WHERE CC_RAISE_NO = :param1 AND is_submit = 'Y')
                                      THEN
                                         1
                                      ELSE
                                         0
                                   END
                                      AS ALL_DONE
                              FROM DUAL";
                var allDone = await _commonService.GetMaximumNumberAsyn<int>(query, _commonService.AddParameter(new string[] { model.CC_RAISE_NO, model.CC_RAISE_NO }));
                if (allDone == 1)
                {
                    var planRepo = _unitOfWork.Repository<CC_CHANGE_PLAN>();
                    var changePlan = await planRepo
                        .Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                        .FirstOrDefaultAsync();

                    if (changePlan != null)
                    {
                        await SendMailAndNotificationToQuality(changePlan, (int)model.UPDATED_BY);
                    }
                }
            }
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task SendMailAndNotificationToCCPlan(CC_CHANGE_PLAN model, int userId)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var user = await _userService.FindAsync((int)model.PLANNED_BY);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());


            var sub = "Need to revise the change plan for CC Record No: " + model.CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_ReviseChangePlanBody(model.CC_RAISE_NO);
            await _emailService.SendEmailAsync(email);


            noti.NOTIFICATION_TITLE = sub;
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/ChangePlan/Index";
            noti.USER_ID = Convert.ToInt32(userId);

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

        private async Task SendMailAndNotificationToImpactAccessors(List<CC_IMPACT_ASSESSMENT> model, int userId)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            email.ToEmail = "";
            foreach(var item in model)
            {
                var user = await _userService.FindAsync((int)item.ASSESSMENT_BY);
                email.ToEmail += user?.EMAIL + ";";
                noti.Viewers.Add(user?.USER_ID.ToString());
            }


            var sub = "Need to revise the impact assessment for CC Record No: " + model.First().CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_ReviseChangePlanBody(model.First().CC_RAISE_NO);
            await _emailService.SendEmailAsync(email);


            noti.NOTIFICATION_TITLE = sub;
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/ImpactAssessment/Index";
            noti.USER_ID = Convert.ToInt32(userId);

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

        private async Task SendMailAndNotificationToQuality(CC_CHANGE_PLAN model, int userId)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var user = await _userService.FindAsync((int)model.QUALITY_APPROVER_ID);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());


            var sub = "Need quality approval for a change plan of CC Record No: " + model.CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_QualityApprovalBody(model.CC_RAISE_NO);
            await _emailService.SendEmailAsync(email);


            noti.NOTIFICATION_TITLE = sub;
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/ChangePlanApproval/Index";
            noti.USER_ID = Convert.ToInt32(userId);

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

        public async Task<string> FilterFuncApprovalList(ReportParams model)
        {
            var query = @"SELECT C.CHANGE_PLAN_FUC_APPROVAL_ID,
                        A.CC_RAISE_NO,
                        A.CC_TITLE,
                        A.MANUFACTURING_SITE,
                        A.LOCATION_OF_CHANGE,
                        C.ENTERED_DATE,
                        C.UPDATED_DATE,
                        TO_CHAR(A.CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE_VW,
                        TO_CHAR(C.CHANGE_PLAN_FUC_APPROVAL_DATE, 'DD/MM/YYYY') PLAN_FUC_APPROVAL_DATE_VW,
                        PRODUCT,
                        A.TYPE_OF_CHANGE,
                        A.NATURE_OF_CHANGE,
                        A.DESCRIPTION_OF_THE_CHANGE,
                        A.JUSTIFICATION_OF_CHANGS,
                        A.MILESTONE,
                        C.IS_SUBMIT,
                        C.FUNCTIONAL_APPROVAL_COMMENT,
                        C.FUNCTIONAL_APPROVAL_STATUS
                    FROM 
                        CC_RAISE A,
                        CC_CHANGE_PLAN_FUNC_APPROVAL C
                    WHERE A.CC_RAISE_NO =C.CC_RAISE_NO
                    AND C.FUNCTIONAL_APPROVER_ID = " + model.USER_ID;

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (C.CHANGE_PLAN_FUC_APPROVAL_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (C.CHANGE_PLAN_FUC_APPROVAL_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            //if (model.BRAND_ID != null && model.BRAND_ID != 0)
            //{
            //    query += " AND B.BRAND_ID = '" + model.BRAND_ID + "'";
            //}

            //if (!string.IsNullOrWhiteSpace(model.PRODUCT_CODE))
            //{
            //    query += " AND A.PRODUCT_CODE = '" + model.PRODUCT_CODE + "'";
            //}

            if (!string.IsNullOrWhiteSpace(model.NATURE_OF_CHANGE))
            {
                query += " AND A.NATURE_OF_CHANGE = '" + model.NATURE_OF_CHANGE + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.SUBMIT_STATUS))
            {
                query += " AND C.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY CC_RAISE_NO";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }
    }
}
