using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels.QMS;
using EQMS.Repository.Interface;
using EQMS.Repository.UnitOfWork;
using EQMS.Service.Interface;
using EQMS.Service.Interface.QMS;
using EQMS.Service.Interface.Security;
using EQMS.Utility;
using EQMS.Utility.Static;

namespace EQMS.Service.Implementation.QMS
{
    public class InitialAssessmentService : BaseService<CUSTOMER_COMPLAINT>, IInitialAssessmentService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;

        public InitialAssessmentService(IUnitOfWork unitOfWork, ICommonServices commonService, IEmailService emailService, IBaseService<USER_INFO> userService, INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }

        public Task<string> GetComplaintNo()
        {
            return Task.FromResult(_commonService.GetMaximumNumber<string>("SELECT FN_GENERATE_COMPLAINT_NO FROM DUAL"));
        }

        public async Task<string> GetPendingComplaintList(string userId)
        {
            var query = @"SELECT DISTINCT ID,
                      COMPLAINT_NO,
                      COMPLAINT_DATE,
                      TITLE_OF_COMPLAINT,
                      COMPLAINT_RECEIVE_DATE,
                      PRODUCT_CODE,
                      IS_SUBMIT,
                      PRODUCT_NAME,
                      PACK_SIZE,
                      BATCH_NO,
                      COMPLAINT_RECEIVE_FROM,
                      COMPLAINT_DETAILS,
                      NATURE_OF_COMPLAINT,
                      MANUFACTURING_SITE,
                      RAISE_BY,
                      ASSIGNED_TO,
                      EDITORY_TYPE,
                      REVIEWER_COMMENTS
        FROM (      --from complaint raise, matched with send_to who can edit data
              SELECT NVL (F.ID, 0) ID,
                     A.COMPLAINT_NO,
                     TO_CHAR (A.COMPLAINT_DATE, 'DD/MM/YYYY') COMPLAINT_DATE,
                     A.TITLE_OF_COMPLAINT,
                     TO_CHAR (A.COMPLAINT_RECEIVE_DATE, 'DD/MM/YYYY')
                        COMPLAINT_RECEIVE_DATE,
                     PRODUCT_CODE,
                     NVL (F.IS_SUBMIT, 'N') IS_SUBMIT,
                     B.SKU_NAME PRODUCT_NAME,
                     B.PACK_SIZE,
                     A.BATCH_NO,
                     A.COMPLAINT_RECEIVE_FROM,
                     A.COMPLAINT_DETAILS,
                     C.NATURE_OF_COMPLAINT_NAME NATURE_OF_COMPLAINT,
                     D.MANUFACTURING_SITE_NAME MANUFACTURING_SITE,
                     E.EMPLOYEE_NAME RAISE_BY,
                     FN_EMPLOYEE_NAME (A.SEND_TO) ASSIGNED_TO,
                     'Editor' EDITORY_TYPE,
                     '' REVIEWER_COMMENTS
                FROM CUSTOMER_COMPLAINT A,
                     PRODUCT_INFO B,
                     NATURE_OF_COMPLAINT_INFO C,
                     MANUFACTURING_SITE_INFO D,
                     USER_INFO E,
                     COMPLAINT_REVIEW_ASSESMENT F
               WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                     AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                     AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                     AND A.COMPLAINT_NO = F.COMPLAINT_NO(+)
                     AND A.RAISE_BY = E.USER_ID
                     AND A.IS_SUBMIT = 'Y'
                     AND A.IS_CANCELED != 'Y'
                     AND NVL (F.IS_SUBMIT, 'N') = 'N'
                     AND (A.SEND_TO = :param1)
                     AND A.COMPLAINT_NO NOT IN (SELECT COMPLAINT_NO
                                                  FROM COMPLAINT_REVIEW)
              
              UNION ALL
              --FROM REVIEW OF INITIAL ASSESSMENT
              SELECT NVL (F.ID, 0) ID,
                     A.COMPLAINT_NO,
                     TO_CHAR (A.COMPLAINT_DATE, 'DD/MM/YYYY') COMPLAINT_DATE,
                     A.TITLE_OF_COMPLAINT,
                     TO_CHAR (A.COMPLAINT_RECEIVE_DATE, 'DD/MM/YYYY')
                        COMPLAINT_RECEIVE_DATE,
                     PRODUCT_CODE,
                     NVL (F.IS_SUBMIT, 'N') IS_SUBMIT,
                     B.SKU_NAME PRODUCT_NAME,
                     B.PACK_SIZE,
                     A.BATCH_NO,
                     A.COMPLAINT_RECEIVE_FROM,
                     A.COMPLAINT_DETAILS,
                     C.NATURE_OF_COMPLAINT_NAME NATURE_OF_COMPLAINT,
                     D.MANUFACTURING_SITE_NAME MANUFACTURING_SITE,
                     E.EMPLOYEE_NAME RAISE_BY,
                     FN_EMPLOYEE_NAME (A.SEND_TO) ASSIGNED_TO,
                     'Editor' EDITORY_TYPE,
                     G.COMMENTS REVIEWER_COMMENTS
                FROM CUSTOMER_COMPLAINT A,
                     PRODUCT_INFO B,
                     NATURE_OF_COMPLAINT_INFO C,
                     MANUFACTURING_SITE_INFO D,
                     USER_INFO E,
                     COMPLAINT_REVIEW_ASSESMENT F,
                     COMPLAINT_REVIEW G
               WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                     AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                     AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                     AND A.COMPLAINT_NO = F.COMPLAINT_NO(+)
                     AND G.STATUS = 'Further Information Reuquired'
                     AND A.RAISE_BY = E.USER_ID
                     AND A.IS_SUBMIT = 'Y'
                     AND A.IS_CANCELED != 'Y'
                     AND A.COMPLAINT_NO = G.COMPLAINT_NO(+)
                     AND NVL (F.IS_SUBMIT, 'N') = 'N'
                     AND (A.SEND_TO = :param1))
    ORDER BY COMPLAINT_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId })));
        }

        public async Task DeleteAttachment(int id)
        {
            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>()
                .Remove(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<string> GetReviewData(string complaintNo)
        {
            var query = "SELECT * FROM COMPLAINT_REVIEW_ASSESMENT WHERE COMPLAINT_NO = :param1";
            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { complaintNo })));
        }

        public async Task<string> GetInvestigators()
        {
            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(@"SELECT U.USER_ID, U.EMAIL, U.USER_NAME,U.EMPLOYEE_NAME, U.EMPLOYEE_ID, U.DESIGNATION  FROM USER_INFO U WHERE U.USER_TYPE_ID=4", _commonService.AddParameter(new string[] { })));
        }

        public async Task Add(CUSTOMER_COMPLAINT complaint)
        {
            //review COMPLAINT_REVIEW
            var crId = GetLastId("COMPLAINT_REVIEW_ASSESMENT", "ID");
            foreach (var reviw in complaint.COMPLAINT_REVIEW_ASSESMENTs)
            {
                reviw.ID = ++crId;
                reviw.COMPLAINT_NO = complaint.COMPLAINT_NO;
                reviw.ENTRY_DATE = DateTime.Now;
                reviw.ASSESMENT_BY = complaint.RAISE_BY;
            }
            _unitOfWork.Repository<COMPLAINT_REVIEW_ASSESMENT>()
                .AddRange(complaint.COMPLAINT_REVIEW_ASSESMENTs.ToList());

            //investigator team
            //var Id = GetLastId("COMPLAINT_INVESTIGATOR", "ID");
            //foreach (var investigator in complaint.COMPLAINT_INVESTIGATORs)
            //{
            //    investigator.ID = ++Id;
            //    investigator.ENTRY_DATE = DateTime.Now;
            //    investigator.COMPLAINT_NO = complaint.COMPLAINT_NO;
            //}
            //_unitOfWork.Repository<COMPLAINT_INVESTIGATOR>().AddRange(complaint.COMPLAINT_INVESTIGATORs.ToList());

            //attachment insert
            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>().AddRange(complaint.CUSTOMER_COMPLAINT_ATTACHMENTs.ToList());

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(CUSTOMER_COMPLAINT complaint)
        {
            var oldReview = (await _commonService.GetDataTableAsyn(@"SELECT * FROM COMPLAINT_REVIEW_ASSESMENT WHERE COMPLAINT_NO = :param1", _commonService.AddParameter(new string[] { complaint.COMPLAINT_NO }))).ToList<COMPLAINT_REVIEW_ASSESMENT>().FirstOrDefault();
            //review complaint_review
            foreach (var assessment in complaint.COMPLAINT_REVIEW_ASSESMENTs)
            {
                assessment.ENTRY_DATE = oldReview.ENTRY_DATE;
                assessment.ASSESMENT_BY = complaint.RAISE_BY;
                if (assessment.IS_SUBMIT == "Y")
                {
                    assessment.SUBMIT_DATE = DateTime.Now;
                    var review = _unitOfWork.Repository<COMPLAINT_REVIEW>().Get()
                        .Where(e => e.COMPLAINT_NO == assessment.COMPLAINT_NO)
                        .FirstOrDefault();
                    if (review != null)
                    {
                        review.IS_SUBMIT = "N";
                    }
                }
            }

            _unitOfWork.Repository<COMPLAINT_REVIEW_ASSESMENT>().UpdateRange(complaint.COMPLAINT_REVIEW_ASSESMENTs.ToList());
            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>().AddRange(complaint.CUSTOMER_COMPLAINT_ATTACHMENTs.ToList());
            await _unitOfWork.SaveChangesAsync();
            if (complaint.COMPLAINT_REVIEW_ASSESMENTs.FirstOrDefault().IS_SUBMIT == "Y")
                await SendMailAndNotification(complaint.COMPLAINT_REVIEW_ASSESMENTs.FirstOrDefault());
        }

        private async Task SendMailAndNotification(COMPLAINT_REVIEW_ASSESMENT model)
        {
            if (model.REVIEWED_BY != null && model.REVIEWED_BY > 0)
            {
                // send email from initial assessment to initial review
                EmailConfiguration email = new();
                NOTIFICATION noti = new();
                var user = await _userService.FindAsync((int)model.REVIEWED_BY);
                email.ToEmail = user?.EMAIL;
                noti.Viewers.Add(model.REVIEWED_BY.ToString());

                var query = @"SELECT COMPLAINT_NO, TITLE_OF_COMPLAINT, FN_PRODUCT_NAME (PRODUCT_CODE) PRODUCT_NAME
                        FROM CUSTOMER_COMPLAINT WHERE COMPLAINT_NO = :param1";

                var data = (await _commonService.GetDataTableAsyn(query,
                    _commonService.AddParameter(new string[] { model.COMPLAINT_NO })))
                    .ToList<ComplaintVM>()
                    .FirstOrDefault();

                var title = data.COMPLAINT_NO + "( " + data.TITLE_OF_COMPLAINT + ")";
                email.Subject = "Complaint for review; Complaint No: " + title;
                email.Body = MailContent.ComplaintAssementBody(title);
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
                noti.NOTIFICATION_TITLE = "Complaint Assessment";
                noti.NOTIFICATION_BODY = "Complaint for review: " + title;
                noti.LINK = "/QMS/ComplaintReview/Index";
                noti.NOTIFICATION_DATE = DateTime.Now;
                noti.COMPANY_ID = 1;
                noti.UNIT_ID = 1;
                noti.USER_ID = Convert.ToInt32(model.ASSESMENT_BY);
                noti.STATUS = Status.Active;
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

            else if(model.STATUS == "Close with Comments")
            {
                // send email from initial assessment to initial review
                EmailConfiguration email = new();
                NOTIFICATION noti = new();

                var query = @"SELECT COMPLAINT_NO, TITLE_OF_COMPLAINT, RAISE_BY, FN_PRODUCT_NAME (PRODUCT_CODE) PRODUCT_NAME
                        FROM CUSTOMER_COMPLAINT WHERE COMPLAINT_NO = :param1";

                var data = (await _commonService.GetDataTableAsyn(query,
                    _commonService.AddParameter(new string[] { model.COMPLAINT_NO })))
                    .ToList<ComplaintVM>()
                    .FirstOrDefault();

                var user = await _userService.FindAsync((int)data.RAISE_BY);
                email.ToEmail = user?.EMAIL;
                noti.Viewers.Add(data.RAISE_BY.ToString());

                

                var title = data.COMPLAINT_NO + "( " + data.TITLE_OF_COMPLAINT + ")";
                email.Subject = "Complaint investigation has been canceled; Complaint No: " + title;
                email.Body = MailContent.ComplaintCanceledBody(title);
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
                noti.NOTIFICATION_TITLE = email.Subject;
                noti.NOTIFICATION_BODY = email.Subject;
                noti.LINK = "/QMS/InitialAssessment/ComplaintAssement";
                noti.NOTIFICATION_DATE = DateTime.Now;
                noti.COMPANY_ID = 1;
                noti.UNIT_ID = 1;
                noti.USER_ID = Convert.ToInt32(model.ASSESMENT_BY);
                noti.STATUS = Status.Active;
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

        public async Task<string> GetAssessment(string complaintNo)
        {
            var query = @"SELECT ID,
                   ENTRY_DATE,
                   COMPLAINT_NO,
                   COMMENTS,
                   STATUS,
                   IS_SUBMIT,
                   ASSESMENT_COMMENT,
                   COMPLAINT_CATEGORY,
                   IMMEDIATE_ACTION,
                   FN_EMPLOYEE_NAME(ASSESMENT_BY) ASSESMENT_BY,
                   FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY,
                   TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') ASSESMENT_DATE,
                   CASE
                      WHEN IS_SUBMIT = 'Y' THEN 'Submitted'
                      ELSE 'Draft'
                   END
                      COMPLAINT_STATUS
              FROM COMPLAINT_REVIEW_ASSESMENT
             WHERE COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { complaintNo })));
        }

        public async Task<string> GetReviewList(ReportParams model)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                   TO_CHAR(D.ENTRY_DATE, 'DD/MM/YYYY') REVIEW_DATE,
                   A.TITLE_OF_COMPLAINT,
                   C.NATURE_OF_COMPLAINT_NAME,
                   B.SKU_NAME PRODUCT_NAME,
                   A.COMPLAINT_RECEIVE_FROM,
                   COMPLAINT_RECEIVE_DATE,
                   D.IS_SUBMIT,
                   D.REVIEWED_BY
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   COMPLAINT_REVIEW_ASSESMENT D
             WHERE     A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.PRODUCT_CODE = B.SKU_CODE
                   AND D.COMPLAINT_NO = A.COMPLAINT_NO
                   AND ASSESMENT_BY=" + model.USER_ID;

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (D.ENTRY_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (D.ENTRY_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.BRAND_ID != null && model.BRAND_ID != 0)
            {
                query += " AND B.BRAND_ID = '" + model.BRAND_ID + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.PRODUCT_CODE))
            {
                query += " AND A.PRODUCT_CODE = '" + model.PRODUCT_CODE + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.NATURE_OF_COMPLAINT_CODE))
            {
                query += " AND A.NATURE_OF_COMPLAINT_CODE = '" + model.NATURE_OF_COMPLAINT_CODE + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.SUBMIT_STATUS))
            {
                query += " AND D.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY COMPLAINT_NO";

            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }
    }
}