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
    public class ImpactAssessmentService : BaseService<CC_IMPACT_ASSESSMENT>, IImpactAssessmentService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;
        public ImpactAssessmentService(IUnitOfWork unitOfWork, ICommonServices commonService, IEmailService emailService, IBaseService<USER_INFO> userService, INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<string> GetRaiseCCList(string userId)
        {
            var query = @"SELECT A.CC_RAISE_NO, B.CC_TITLE, CAME_FROM,
                   TO_CHAR(B.CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE
              FROM (SELECT A.CC_RAISE_NO, '' CAME_FROM
          
                      FROM CC_REVIEW A, CC_REVIEW_IMPACT_ASSESSOR B
                     WHERE     A.REVIEW_ID = B.REVIEW_ID
                           AND A.REVIEW_STATUS = 'Approved'
                           AND A.IS_SUBMIT = 'Y'
                           AND B.IMPACT_ASSESSOR_ID = :param1
                           AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                       FROM CC_IMPACT_ASSESSMENT
                                                      WHERE ASSESSMENT_BY = :param2)
                    UNION
                    
                    SELECT A.CC_RAISE_NO, CAME_FROM
                      FROM CC_IMPACT_ASSESSMENT A, CC_REVIEW_IMPACT_ASSESSOR B
                     WHERE     A.IS_SUBMIT = 'N'
                           AND A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND B.IMPACT_ASSESSOR_ID = :param2
                           AND A.CC_RAISE_NO IN (SELECT CC_RAISE_NO
                                                 FROM CC_CHANGE_PLAN
                                                WHERE IS_SUBMIT = 'Y')) A,
                   CC_RAISE B
             WHERE A.CC_RAISE_NO = B.CC_RAISE_NO";


            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId, userId })));
        }

        public async Task<string> GetImpactAssessment(string raiseCCNo)
        {
            var query = @"SELECT
                           IMPACT_ASSESSMENT_ID,
                           TO_CHAR(IMPACT_ASSESSMENT_DATE, 'DD/MM/YYYY') ASSESSMENT_DATE,
                           CC_RAISE_NO,
                           FN_EMPLOYEE_NAME(ASSESSMENT_BY) ASSESSMENT_BY_NAME,
                           RISK_ASSESSMENT,
                           TO_CHAR(UPDATED_DATE, 'DD/MM/YYYY') UPDATED_DATE_VW,
                           IS_SUBMIT
                    FROM CC_IMPACT_ASSESSMENT
                    WHERE CC_RAISE_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo })));
        }

        public async Task<string> GetImpactAssessmentByUserId(string raiseCCNo, string userId)
        {
            var query = @"SELECT
                           IMPACT_ASSESSMENT_ID,
                           TO_CHAR(IMPACT_ASSESSMENT_DATE, 'DD/MM/YYYY') ASSESSMENT_DATE,
                           CC_RAISE_NO,
                           FN_EMPLOYEE_NAME(ASSESSMENT_BY) ASSESSMENT_BY_NAME,
                           RISK_ASSESSMENT,
                           TO_CHAR(UPDATED_DATE, 'DD/MM/YYYY') UPDATED_DATE_VW,
                           IS_SUBMIT
                    FROM CC_IMPACT_ASSESSMENT
                    WHERE CC_RAISE_NO = :param1
                    AND ASSESSMENT_BY = :param2";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo, userId })));
        }

        public async Task<string> FilterAssessment(ReportParams model)
        {
            var query = @"SELECT C.IMPACT_ASSESSMENT_ID, A.CC_RAISE_NO,
                           A.CC_TITLE,
                           A.NATURE_OF_CHANGE,
                           TO_CHAR(A.CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE,
                           PRODUCT,
                           C.RISK_ASSESSMENT,
                           D.REVIEW_STATUS,
                           C.IS_SUBMIT
                      FROM CC_RAISE A,
                           CC_IMPACT_ASSESSMENT C,
                           CC_REVIEW D
                     WHERE
                           C.CC_RAISE_NO = A.CC_RAISE_NO
                           AND C.CC_RAISE_NO = D.CC_RAISE_NO
                           AND C.UPDATED_BY = :param1 ";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (C.IMPACT_ASSESSMENT_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (C.IMPACT_ASSESSMENT_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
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

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { model.USER_ID })));
        }


        public async Task Add(CC_IMPACT_ASSESSMENT model)
        {
            model.IMPACT_ASSESSMENT_ID = GetLastId("CC_IMPACT_ASSESSMENT", "IMPACT_ASSESSMENT_ID") + 1;
            model.IMPACT_ASSESSMENT_DATE = DateTime.Now;

            _unitOfWork.Repository<CC_IMPACT_ASSESSMENT>()
                .Add(model);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(CC_IMPACT_ASSESSMENT model)
        {
            CC_IMPACT_ASSESSMENT oldImpactAssesment;
            try
            {
                oldImpactAssesment = (await _commonService.GetDataTableAsyn(@"SELECT * FROM CC_IMPACT_ASSESSMENT WHERE IMPACT_ASSESSMENT_ID = :param1", _commonService.AddParameter(new string[] { model.IMPACT_ASSESSMENT_ID.ToString() })))
                   .ToList<CC_IMPACT_ASSESSMENT>()
                   .FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }

            model.ENTERED_BY = oldImpactAssesment.ENTERED_BY;
            model.ENTERED_TERMINAL = oldImpactAssesment.ENTERED_TERMINAL;
            model.ENTERED_DATE = oldImpactAssesment.ENTERED_DATE;
            model.IMPACT_ASSESSMENT_DATE = DateTime.Now;

            if (model.IS_SUBMIT == "Y")
            {
                var approval = await _unitOfWork.Repository<CC_CHANGE_PLAN>().Get()
                    .Where(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();
                if (approval != null)
                {
                    approval.IS_SUBMIT = "N";
                    approval.CAME_FROM = "Impact Assessment";
                    _unitOfWork.Repository<CC_CHANGE_PLAN>().Edit(approval);
                }

                var query = @"SELECT CASE (SELECT COUNT (*)
                                           FROM CC_REVIEW_IMPACT_ASSESSOR
                                          WHERE CC_RAISE_NO = :param1)
                                      WHEN (SELECT COUNT (*)+1
                                              FROM CC_IMPACT_ASSESSMENT
                                             WHERE CC_RAISE_NO = :param2 AND is_submit = 'Y')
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
                    var reviewQuery = @"SELECT * FROM CC_REVIEW WHERE CC_RAISE_NO = :param1";
                    var review = (await _commonService.GetDataTableAsyn(reviewQuery, _commonService.AddParameter(new string[] { model.CC_RAISE_NO }))).ToList<CC_REVIEW>().FirstOrDefault();
                    if (review != null)
                    {
                        await SendMailAndNotification(review);
                    }
                }
            }

            _unitOfWork.Repository<CC_IMPACT_ASSESSMENT>().Edit(model);

            await _unitOfWork.SaveChangesAsync();
        }


        private async Task SendMailAndNotification(CC_REVIEW model)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var user = await _userService.FindAsync((int)model.COORDINATOR_ID);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());


            var sub = "Impact assessment completed for CC Record No: " + model.CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_ImpactAssessmentCompleteBody(model.CC_RAISE_NO);
            await _emailService.SendEmailAsync(email);


            noti.NOTIFICATION_TITLE = sub;
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/ChangePlan/Index";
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
    }
}
