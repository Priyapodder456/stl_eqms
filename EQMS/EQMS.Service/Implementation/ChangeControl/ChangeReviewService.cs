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
    public class ChangeReviewService : BaseService<CC_REVIEW>, IChangeReviewService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;
        public ChangeReviewService(IUnitOfWork unitOfWork, ICommonServices commonService, IEmailService emailService, IBaseService<USER_INFO> userService, INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<string> GetCCRaiseList(string userId)
        {
            var query = @"SELECT CC_RAISE_ID,
                   CC_RAISE_NO,
                   TO_CHAR(CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE,
                   CC_TITLE
              FROM CC_RAISE
             WHERE     REVIEWER_ID = :param1
                   AND IS_SUBMIT = 'Y'
                   AND CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                             FROM CC_REVIEW
                                            WHERE    (REVIEW_STATUS = 'Further Information Required'
                                                      AND IS_SUBMIT = 'Y')
                                                  OR REVIEW_STATUS = 'Approved'
                                                  OR REVIEW_STATUS = 'Reject-Cancelled')";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId })));
        }

        public async Task<string> GetReviewList(ReportParams model)
        {
            var query = @"SELECT C.REVIEW_ID, A.CC_RAISE_NO,
                           A.CC_TITLE,
                           A.NATURE_OF_CHANGE,
                           PRODUCT,
                           TO_CHAR(A.CC_RAISE_DATE, 'DD/MM/YYYY') AS CC_RAISE_DATE,
                           TO_CHAR(C.START_DATE, 'DD/MM/YYYY') AS START_DATE_VW,
                           TO_CHAR(C.END_DATE, 'DD/MM/YYYY') AS END_DATE_VW,
                           C.IS_SUBMIT,
                           C.REVIEW_COMMENT,
                           C.REVIEW_STATUS,
                           C.COORDINATOR_ID,
                           TO_CHAR(C.REVIEW_DATE, 'DD/MM/YYYY') REVIEW_DATE
                      FROM CC_RAISE A,
                           CC_REVIEW C
                     WHERE
                           C.CC_RAISE_NO = A.CC_RAISE_NO
                           AND C.REVIEWER_ID = :param1 ";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (C.REVIEW_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (C.REVIEW_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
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

            query += " AND A.REVIEWER_ID = :param2 ORDER BY CC_RAISE_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { model.USER_ID, model.USER_ID })));
        }
        public async Task Add(CC_REVIEW model)
        {
            model.REVIEW_ID = GetLastId("CC_REVIEW", "REVIEW_ID") + 1;
            model.REVIEW_DATE = DateTime.Now;

            //investigator team
            var Id = GetLastId("CC_REVIEW_IMPACT_ASSESSOR", "ID");

            //var userName = User.GetUserName();
            model.CC_REVIEW_IMPACT_ASSESSORs = model.CC_REVIEW_IMPACT_ASSESSORs
                   .Where(e => e.IMPACT_ASSESSOR_ID != null && e.IMPACT_ASSESSOR_ID != 0)
                   .ToList();

            if (model.REVIEW_STATUS == "Further Information Required" || model.REVIEW_STATUS == "Reject-Cancelled")
            {
                model.CC_REVIEW_IMPACT_ASSESSORs = null;
            }

            if (model.CC_REVIEW_IMPACT_ASSESSORs != null)
            {
                foreach (var impact in model.CC_REVIEW_IMPACT_ASSESSORs)
                {
                    impact.ID = ++Id;
                    impact.CC_RAISE_NO = model.CC_RAISE_NO;
                    impact.REVIEW_ID = model.REVIEW_ID;
                    impact.ENTERED_DATE = DateTime.Now;
                    impact.ENTERED_BY = model.ENTERED_BY;
                    impact.ENTERED_TERMINAL = model.ENTERED_TERMINAL;
                }
            }

            _unitOfWork.Repository<CC_REVIEW>()
                .Add(model);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(CC_REVIEW model)
        {
            CC_REVIEW oldReview = (await _commonService.GetDataTableAsyn(@"SELECT * FROM CC_REVIEW WHERE REVIEW_ID = :param1",
                    _commonService.AddParameter(new string[] { model.REVIEW_ID.ToString() })))
               .ToList<CC_REVIEW>()
               .FirstOrDefault();

            model.ENTERED_BY = oldReview?.ENTERED_BY;
            model.ENTERED_BY = oldReview?.ENTERED_BY;
            model.ENTERED_TERMINAL = oldReview?.ENTERED_TERMINAL;

            var oldAccessors = (await _commonService.GetDataTableAsyn(@"SELECT * FROM CC_REVIEW_IMPACT_ASSESSOR WHERE CC_RAISE_NO = :param1",
                    _commonService.AddParameter(new string[] { model.CC_RAISE_NO })))
                    .ToList<CC_REVIEW_IMPACT_ASSESSOR>();


            var Id = GetLastId("CC_REVIEW_IMPACT_ASSESSOR", "ID");

            if(model.REVIEW_STATUS == "Further Information Required" || model.REVIEW_STATUS == "Reject-Cancelled")
            {
                model.CC_REVIEW_IMPACT_ASSESSORs = null;
            }

            if(model.CC_REVIEW_IMPACT_ASSESSORs != null)
            {
                foreach (var impact in model.CC_REVIEW_IMPACT_ASSESSORs)
                {
                    if (impact.ID == 0)
                    {
                        impact.ID = ++Id;
                        impact.CC_RAISE_NO = model.CC_RAISE_NO;
                        impact.REVIEW_ID = model.REVIEW_ID;
                        impact.ENTERED_DATE = DateTime.Now;
                        impact.ENTERED_TERMINAL = model.UPDATED_TERMINAL;
                        impact.ENTERED_BY = model.UPDATED_BY;

                        _unitOfWork.Repository<CC_REVIEW_IMPACT_ASSESSOR>().Add(impact);
                    }
                    else
                    {
                        impact.UPDATED_BY = model.UPDATED_BY.ToString();
                        impact.UPDATED_DATE = DateTime.Now;
                        impact.UPDATED_TERMINAL = model.UPDATED_TERMINAL;
                        _unitOfWork.Repository<CC_REVIEW_IMPACT_ASSESSOR>().Edit(impact);
                    }
                }
            }

            var garbage = oldAccessors.Where(e => !model.CC_REVIEW_IMPACT_ASSESSORs.Any(x => x.ID == e.ID))
                .ToList();

            if (garbage.Count > 0)
            {
                _unitOfWork.Repository<CC_REVIEW_IMPACT_ASSESSOR>().RemoveRange(garbage.ToList());
            }

            //model.CC_IMPACT_ASSESSMENT
            _unitOfWork.Repository<CC_REVIEW>().Edit(model);

            if(model.IS_SUBMIT == "Y" && model.REVIEW_STATUS == "Further Information Required")
            {
                var raise = await _unitOfWork.Repository<CC_RAISE>().Get()
                    .Where(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();

                raise.IS_SUBMIT = "N";
                await SendBackMailAndNotification(raise);
            }
            else if(model.IS_SUBMIT == "Y" && model.REVIEW_STATUS == "Approved")
            {
                await SendMailAndNotification(model);
            }
            else if(model.IS_SUBMIT == "Y")
            {
                var raise = await _unitOfWork.Repository<CC_RAISE>().Get()
                    .Where(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();

                await SendRejectMailAndNotification(raise);
            }

            await _unitOfWork.SaveChangesAsync();
        }


        private async Task SendBackMailAndNotification(CC_RAISE model)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var user = await _userService.FindAsync((int)model.RISER_ID);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());


            var sub = "Need futher information for Change Control Raise: " + model.CC_RAISE_NO + " - " + model.CC_TITLE;
            email.Subject = sub;
            email.Body = MailContent.CC_ReviewBackBody(model.CC_TITLE);
            await _emailService.SendEmailAsync(email);


            noti.NOTIFICATION_TITLE = "Need futher information for Complaint Raise";
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/RaiseCC/Index";
            noti.USER_ID = Convert.ToInt32(model.RISER_ID);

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
        private async Task SendRejectMailAndNotification(CC_RAISE model)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var user = await _userService.FindAsync((int)model.RISER_ID);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());


            var sub = "Change Control request has been canceled: " + model.CC_RAISE_NO + " - " + model.CC_TITLE;
            email.Subject = sub;
            email.Body = MailContent.CC_ReviewRejectBody(model.CC_TITLE);
            await _emailService.SendEmailAsync(email);

            noti.NOTIFICATION_TITLE = "Change Control request has been canceled";
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/ChangeReview/Index";
            noti.USER_ID = Convert.ToInt32(model.RISER_ID);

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

        private async Task SendMailAndNotification(CC_REVIEW model)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();
            email.ToEmail = "";
            foreach (var item in model.CC_REVIEW_IMPACT_ASSESSORs)
            {
                var user = await _userService.FindAsync((int)item.IMPACT_ASSESSOR_ID);
                email.ToEmail += user?.EMAIL + ";";
                noti.Viewers.Add(user?.USER_ID.ToString());
            }


            var sub = "Change Control Raised to assess the impact: " + model.CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_ReviewForwardBody(model.CC_RAISE_NO);
            await _emailService.SendEmailAsync(email);


            noti.NOTIFICATION_TITLE = sub;
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/ImpactAssessment/Index";
            noti.USER_ID = Convert.ToInt32(model.REVIEWER_ID);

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

        public async Task<string> GetAccessor(string ccRaiseNo)
        {
            var query = @"SELECT IMPACT_ASSESSOR_ID,
                   CC_RAISE_NO,
                   B.EMPLOYEE_NAME,
                   B.EMAIL,
                   B.DESIGNATION
              FROM CC_REVIEW_IMPACT_ASSESSOR A, USER_INFO B
              WHERE A.IMPACT_ASSESSOR_ID = B.USER_ID
              AND CC_RAISE_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { ccRaiseNo })));
        }

        public async Task<string> GetCCReview(string ccRaiseNo)
        {
            var query = @"SELECT REVIEW_ID,
                   TO_CHAR(REVIEW_DATE, 'DD/MM/YYY') REVIEW_DATE,
                   CC_RAISE_NO,
                   REVIEW_COMMENT,
                   REVIEW_STATUS,
                   REVIEWER_ID,
                   FN_EMPLOYEE_NAME(REVIEWER_ID) REVIEWER_NAME,
                   COORDINATOR_ID,
                   FN_EMPLOYEE_NAME(COORDINATOR_ID) COORDINATOR_NAME,
                   IS_SUBMIT,
                   TO_CHAR(START_DATE, 'DD/MM/YYY') START_DATE,
                   TO_CHAR(END_DATE, 'DD/MM/YYY') END_DATE
              FROM CC_REVIEW
             WHERE CC_RAISE_NO = :param1";
            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { ccRaiseNo })));
        }
    }
}


