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
    public class QualityReviewerService : BaseService<CC_QUALITY_FINAL_APPROVAL>, IQualityReviewerService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;
        public QualityReviewerService(IUnitOfWork unitOfWork, ICommonServices commonService, IEmailService emailService, IBaseService<USER_INFO> userService, INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }
        public async Task<string> GetImplementationRaiseList(string userId)
        {
            var query = @"SELECT A.CC_RAISE_NO,
                   A.CC_TITLE,
                   TO_CHAR (A.CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE
              FROM CC_RAISE A,
                   (SELECT A.CC_RAISE_NO
                      FROM CC_IMPLEMENTATION A
                     WHERE     A.IS_SUBMIT = 'Y'
                           AND QUALITY_FINAL_APPROVER_ID = :param1
                           AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                       FROM CC_QUALITY_FINAL_APPROVAL)
                    UNION
                    SELECT A.CC_RAISE_NO
                      FROM CC_QUALITY_FINAL_APPROVAL A, CC_IMPLEMENTATION B
                     WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND A.IS_SUBMIT = 'N'
                           AND A.REVIEW_STATUS = 'Review Implementation'
                           AND B.QUALITY_FINAL_APPROVER_ID = :param2
                           AND B.IS_SUBMIT = 'Y') B
             WHERE A.CC_RAISE_NO = B.CC_RAISE_NO";


            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId, userId })));
        }

        public async Task<string> GetImplementationData(string raiseCCNo)
        {
            var query = @"SELECT A.IMPLEMENTATION_ID,
                   TO_CHAR (A.IMPLEMENTATION_DATE, 'DD/MM/YYYY') IMPLEMENTATION_DATE_VW,
                   A.CC_RAISE_NO,
                   QUALITY_FINAL_APPROVER_ID,
                   FN_EMPLOYEE_NAME (A.QUALITY_FINAL_APPROVER_ID) USER_NAME,
                   IS_SUBMIT
              FROM CC_IMPLEMENTATION A
             WHERE CC_RAISE_NO = :Param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo })));
        }

        public async Task<string> GetQualityReviewData(string raiseCCNo)
        {
            var query = @"SELECT QUALITY_FINAL_APPROVAL_ID,
                   TO_CHAR (QUALITY_FINAL_APPROVAL_DATE, 'DD/MM/YYYY')
                      QUALITY_FINAL_APPROVAL_DATE_VW,
                   CC_RAISE_NO,
                   REVIEW_SUMMARY,
                   REVIEW_STATUS,
                   REVIEWER_ID,
                   FN_EMPLOYEE_NAME(REVIEWER_ID) REVIEWER_NAME,
                   IS_SUBMIT
              FROM CC_QUALITY_FINAL_APPROVAL
             WHERE CC_RAISE_NO = :Param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo })));
        }

        public async Task<string> FilterQualityReviewList(ReportParams model)
        {
            var query = @"SELECT C.QUALITY_FINAL_APPROVAL_ID,
                        TO_CHAR(C.QUALITY_FINAL_APPROVAL_DATE, 'DD/MM/YYYY') QUALITY_FINAL_APPROVAL_DATE_VW,
                        A.CC_RAISE_NO,
                        A.CC_TITLE,
                        A.MANUFACTURING_SITE,
                        A.LOCATION_OF_CHANGE,
                        PRODUCT,
                        A.TYPE_OF_CHANGE,
                        C.REVIEW_SUMMARY,
                        C.REVIEW_STATUS,
                        C.IS_SUBMIT,
                        A.NATURE_OF_CHANGE,
                        A.DESCRIPTION_OF_THE_CHANGE,
                        A.JUSTIFICATION_OF_CHANGS,
                        A.MILESTONE
                    FROM CC_RAISE A, CC_QUALITY_FINAL_APPROVAL C
                    WHERE
                        A.CC_RAISE_NO = C.CC_RAISE_NO
                        AND C.REVIEWER_ID = " + model.USER_ID;

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (C.QUALITY_FINAL_APPROVAL_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (C.QUALITY_FINAL_APPROVAL_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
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
        public async Task Add(CC_QUALITY_FINAL_APPROVAL model)
        {

            model.QUALITY_FINAL_APPROVAL_ID = GetLastId("CC_QUALITY_FINAL_APPROVAL", "QUALITY_FINAL_APPROVAL_ID") + 1;


            _unitOfWork.Repository<CC_QUALITY_FINAL_APPROVAL>()
                .Add(model);
            if (model.IS_SUBMIT == "Y" && model.REVIEW_STATUS == "Review Implementation")
            {
                var implementationRepo = _unitOfWork.Repository<CC_IMPLEMENTATION>();
                var implementation = await implementationRepo
                    .Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();

                implementation.IS_SUBMIT = "N";
                implementationRepo.Edit(implementation);
            }


            await _unitOfWork.SaveChangesAsync();
        }
        public async Task Update(CC_QUALITY_FINAL_APPROVAL model)
        {
            CC_QUALITY_FINAL_APPROVAL oldQualityFinal = (await _commonService
                .GetDataTableAsyn(@"SELECT *
                            FROM CC_QUALITY_FINAL_APPROVAL
                            WHERE QUALITY_FINAL_APPROVAL_ID = :param1",
                _commonService.AddParameter(new string[] { model.QUALITY_FINAL_APPROVAL_ID.ToString() })))
               .ToList<CC_QUALITY_FINAL_APPROVAL>()
               .FirstOrDefault();
            model.QUALITY_FINAL_APPROVAL_ID = oldQualityFinal.QUALITY_FINAL_APPROVAL_ID;
            model.ENTERED_BY = oldQualityFinal.ENTERED_BY;
            model.ENTERED_DATE = oldQualityFinal.ENTERED_DATE;
            model.ENTERED_TERMINAL = oldQualityFinal.ENTERED_TERMINAL;

            _unitOfWork.Repository<CC_QUALITY_FINAL_APPROVAL>().Edit(model);


            if (model.IS_SUBMIT == "Y")
            {
                var ImplementationRepo = _unitOfWork.Repository<CC_IMPLEMENTATION>();
                var implementation = await ImplementationRepo
                    .Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();

                if(model.REVIEW_STATUS == "Review Implementation")
                {
                    implementation.IS_SUBMIT = "N";
                    implementation.UPDATED_DATE = DateTime.Now;
                    implementation.UPDATED_BY = model.UPDATED_BY;
                    ImplementationRepo.Edit(implementation);

                    await SendMailAndNotificationToImplementor(implementation, (int)model.UPDATED_BY);
                }
                else
                {
                    await SendMailAndNotificationToCoordinator(implementation, (int)model.UPDATED_BY);
                }
            }
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task SendMailAndNotificationToImplementor(CC_IMPLEMENTATION model, int userId)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var user = await _userService.FindAsync((int)model.IMPLEMENTED_BY_ID);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());


            var sub = "Need to review the implementation of CC Record No: " + model.CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_ImplementationReviewBody(model.CC_RAISE_NO);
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
        private async Task SendMailAndNotificationToCoordinator(CC_IMPLEMENTATION model, int userId)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var user = await _userService.FindAsync((int)model.IMPLEMENTED_BY_ID);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());


            var sub = "Quality review has done for CC Record No: " + model.CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_CloseBody(model.CC_RAISE_NO);
            await _emailService.SendEmailAsync(email);

            noti.NOTIFICATION_TITLE = sub;
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/QualityReview/Index";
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
