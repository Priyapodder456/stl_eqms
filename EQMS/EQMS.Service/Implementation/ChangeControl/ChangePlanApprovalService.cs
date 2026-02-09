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
    public class ChangePlanApprovalService : BaseService<CC_CHANGE_PLAN_APPROVAL>, IChangePlanApprovalService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;
        public ChangePlanApprovalService(IUnitOfWork unitOfWork, ICommonServices commonService, IEmailService emailService, IBaseService<USER_INFO> userService, INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<string> GetFuncApprovalList(string userId)
        {
            var query = @"SELECT A.CC_RAISE_NO,
                   A.CC_TITLE,
                   TO_CHAR (A.CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE
              FROM CC_RAISE A,
                   (SELECT A.CC_RAISE_NO
                      FROM CC_CHANGE_PLAN A,
                           CC_CHANGE_PLAN_FUNC_APPROVAL B,
                           CC_CHANGE_PLAN_FUNC_APPROVER C
                     WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND B.CC_RAISE_NO = C.CC_RAISE_NO
                           AND B.FUNCTIONAL_APPROVER_ID = C.FUNCTIONAL_APPROVER_ID
                           AND A.IS_SUBMIT = 'Y'
                           AND B.IS_SUBMIT = 'Y'
                           AND B.FUNCTIONAL_APPROVAL_STATUS = 'Approved'
                           AND A.QUALITY_APPROVER_ID = :param1
                           AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                       FROM CC_CHANGE_PLAN_APPROVAL)
                           AND (SELECT COUNT (*)
                                  FROM CC_CHANGE_PLAN_FUNC_APPROVER
                                 WHERE CC_RAISE_NO = A.CC_RAISE_NO) =
                                  (SELECT COUNT (*)
                                     FROM CC_CHANGE_PLAN_FUNC_APPROVAL
                                    WHERE CC_RAISE_NO = A.CC_RAISE_NO AND IS_SUBMIT = 'Y')
                    UNION
                    SELECT A.CC_RAISE_NO
                      FROM CC_CHANGE_PLAN_APPROVAL A, CC_CHANGE_PLAN B
                     WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND A.IS_SUBMIT = 'N'
                           AND A.QUALITY_APPROVAL_STATUS <> 'Approved'
                           AND B.QUALITY_APPROVER_ID = :param2) b
             WHERE A.CC_RAISE_NO = B.CC_RAISE_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId, userId })));
        }
        public async Task<string> GetFunctionalApproval(string raiseCCNo)
        {
            var query = @"SELECT CHANGE_PLAN_FUC_APPROVAL_ID,
                   TO_CHAR(CHANGE_PLAN_FUC_APPROVAL_DATE, 'DD/MM/YYYY') CHANGE_PLAN_FUC_APPROVAL_DATE,
                   CC_RAISE_NO,
                   FUNCTIONAL_APPROVER_ID,
                   FUNCTIONAL_APPROVAL_STATUS,
                   FUNCTIONAL_APPROVAL_COMMENT,
                   IS_SUBMIT,
                   TO_CHAR (CHANGE_PLAN_FUC_APPROVAL_DATE, 'DD/MM/YYYY')
                      CHANGE_PLAN_FUC_APPROVAL_DATE,
                      FN_EMPLOYEE_NAME(FUNCTIONAL_APPROVER_ID) USER_NAME
              FROM CC_CHANGE_PLAN_FUNC_APPROVAL
             WHERE CC_RAISE_NO = :Param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo })));

        }
        public async Task<string> FilterPlanApprovalList(ReportParams model)
        {
            var query = @"SELECT C.CHANGE_PLAN_APPROVAL_ID,
                        A.CC_RAISE_NO,
                        A.CC_TITLE,
                        A.MANUFACTURING_SITE,
                        A.LOCATION_OF_CHANGE,
                        PRODUCT,
                        A.TYPE_OF_CHANGE,
                        TO_CHAR(C.CHANGE_PLAN_APPROVAL_DATE, 'DD/MM/YYYY') CHANGE_PLAN_APPROVAL_DATE_VW,
                        A.NATURE_OF_CHANGE,
                        A.DESCRIPTION_OF_THE_CHANGE,
                        A.JUSTIFICATION_OF_CHANGS,
                        A.MILESTONE,
                        C.IS_SUBMIT,
                        C.QUALITY_APPROVAL_COMMENT,
                        C.QUALITY_APPROVAL_STATUS
                    FROM 
                        CC_RAISE A,
                        CC_CHANGE_PLAN_APPROVAL C
                    WHERE 
                    A.CC_RAISE_NO =C.CC_RAISE_NO
                    AND C.QUALITY_APPROVER_ID = " + model.USER_ID;

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (C.CHANGE_PLAN_APPROVAL_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (C.CHANGE_PLAN_APPROVAL_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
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
        public async Task Add(CC_CHANGE_PLAN_APPROVAL model)
        {

            model.CHANGE_PLAN_APPROVAL_ID = GetLastId("CC_CHANGE_PLAN_APPROVAL", "CHANGE_PLAN_APPROVAL_ID") + 1;


            _unitOfWork.Repository<CC_CHANGE_PLAN_APPROVAL>()
                .Add(model);
            if (model.IS_SUBMIT == "Y" && model.QUALITY_APPROVAL_STATUS == "Revise CC Plan")
            {
                var planRepo = _unitOfWork.Repository<CC_CHANGE_PLAN>();
                var changePlan = await planRepo
                    .Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();

                changePlan.IS_SUBMIT = "N";
                planRepo.Edit(changePlan);
            }
            if (model.IS_SUBMIT == "Y" && model.QUALITY_APPROVAL_STATUS == "Revise Impact Assessment")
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
        public async Task Update(CC_CHANGE_PLAN_APPROVAL model)
        {
            CC_CHANGE_PLAN_APPROVAL oldPlanApproval = (await _commonService
                .GetDataTableAsyn(
                @"SELECT * FROM CC_CHANGE_PLAN_APPROVAL 
                    WHERE CHANGE_PLAN_APPROVAL_ID = :param1",
                _commonService.AddParameter(new string[] { model.CHANGE_PLAN_APPROVAL_ID.ToString() })))
               .ToList<CC_CHANGE_PLAN_APPROVAL>()
               .FirstOrDefault();

            //model.CHANGE_PLAN_APPROVAL_ID = oldPlanApproval.CHANGE_PLAN_APPROVAL_ID;
            model.QUALITY_APPROVER_ID = oldPlanApproval.QUALITY_APPROVER_ID;
            model.ENTERED_BY = oldPlanApproval.ENTERED_BY;
            model.ENTERED_DATE = oldPlanApproval.ENTERED_DATE;
            model.ENTERED_TERMINAL = oldPlanApproval.ENTERED_TERMINAL;
            _unitOfWork.Repository<CC_CHANGE_PLAN_APPROVAL>().Edit(model);
            if (model.IS_SUBMIT == "Y" && model.QUALITY_APPROVAL_STATUS == "Revise CC Plan")
            {
                var planRepo = _unitOfWork.Repository<CC_CHANGE_PLAN>();
                var changePlan = await planRepo
                    .Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();

                changePlan.IS_SUBMIT = "N";
                changePlan.CAME_FROM = "Change Plan Approval";
                planRepo.Edit(changePlan);
                await _unitOfWork.SaveChangesAsync();
                await SendMailAndNotificationToCCPlan(changePlan, (int)model.UPDATED_BY);
            }
            else if (model.IS_SUBMIT == "Y" && model.QUALITY_APPROVAL_STATUS == "Revise Impact Assessment")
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
                    impactAssessment.CAME_FROM = "Change Plan Approval";
                    impactAssessmentRepo.Edit(impactAssessment);
                }

                // Save changes to the database
                await _unitOfWork.SaveChangesAsync();
                await SendMailAndNotificationToImpactAccessors(impactAssessments, (int)model.UPDATED_BY);
            }
            else if (model.IS_SUBMIT == "Y" && model.QUALITY_APPROVAL_STATUS == "Approved")
            {
                var reviewQuery = @"SELECT * FROM CC_REVIEW WHERE CC_RAISE_NO = :param1";
                var review = (await _commonService.GetDataTableAsyn(reviewQuery, _commonService.AddParameter(new string[] { model.CC_RAISE_NO }))).ToList<CC_REVIEW>().FirstOrDefault();
                if (review != null)
                {
                    await _unitOfWork.SaveChangesAsync();
                    await SendMailAndNotificationToImplemantor(review, (int)model.UPDATED_BY);
                    await SendMailAndNotificationToActionResponsible(review.CC_RAISE_NO, (int)model.UPDATED_BY);
                }
            }
            else
            {
                await _unitOfWork.SaveChangesAsync();
            }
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
            foreach (var item in model)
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

        private async Task SendMailAndNotificationToImplemantor(CC_REVIEW model, int userId)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var user = await _userService.FindAsync((int)model.COORDINATOR_ID);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());

            var sub = "Quality approval is finished for a change plan of CC Record No: " + model.CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_ImplementationBody(model.CC_RAISE_NO);
            await _emailService.SendEmailAsync(email);


            noti.NOTIFICATION_TITLE = sub;
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/Implementation/Index";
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

        private async Task SendMailAndNotificationToActionResponsible(string CC_RAISE_NO, int userId)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var responsiblePersons = _unitOfWork.Repository<CC_CHANGE_PLAN_ACTION_SUMMARY>().Get()
                .Where(e => e.CC_RAISE_NO == CC_RAISE_NO)
                .Select(e => e.RESPONSIBILITY)
                .Distinct()
                .ToList();

            email.ToEmail = "";

            foreach (var item in responsiblePersons)
            {
                var user = await _userService.FindAsync((int)item);
                email.ToEmail += user?.EMAIL + ";";
                noti.Viewers.Add(user?.USER_ID.ToString());
            }

            //var user = await _userService.FindAsync((int)model.COORDINATOR_ID);
            //email.ToEmail = user.EMAIL;
            //noti.Viewers.Add(user?.USER_ID.ToString());

            var sub = "You are responsible for an action or more in a change plan of CC Record No: " + CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_ImplementationBody(CC_RAISE_NO);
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
    }
}
