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
using Microsoft.EntityFrameworkCore;

namespace EQMS.Service.Implementation.QMS
{
    public class ComplaintReviewService : BaseService<COMPLAINT_REVIEW>, IComplaintReviewService
    {
        private readonly ICommonServices _commonService;
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IEmailService _emailService;
        private readonly ILogError _logger;
        private readonly IBaseService<USER_INFO> _userService;

        public ComplaintReviewService(IUnitOfWork unitOfWork,
            ICommonServices commonservice, ILogError logError,
            IEmailService emailService,
            INotificationService notificationService,
            IBaseService<USER_INFO> userService) : base(unitOfWork, commonservice)
        {
            _commonService = commonservice;
            _notificationService = notificationService;
            _emailService = emailService;
            _logger = logError;
            _userService = userService;
            _unitOfWork = unitOfWork;
        }

        public async Task<string> GetComplaintList(string userId)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                   B.TITLE_OF_COMPLAINT,
                   TO_CHAR (B.COMPLAINT_DATE, 'DD/MM/YYYY') COMPLAINT_DATE,
                   TO_CHAR (B.COMPLAINT_RECEIVE_DATE, 'DD/MM/YYYY')
                      COMPLAINT_RECEIVE_DATE,
                   PRODUCT_CODE,
                   C.SKU_NAME PRODUCT_NAME,
                   C.PACK_SIZE,
                   B.BATCH_NO,
                   B.COMPLAINT_RECEIVE_FROM,
                   B.COMPLAINT_DETAILS,
                   D.NATURE_OF_COMPLAINT_NAME NATURE_OF_COMPLAINT,
                   E.MANUFACTURING_SITE_NAME MANUFACTURING_SITE,
                   FN_EMPLOYEE_NAME (B.RAISE_BY) RAISE_BY,
                   FN_EMPLOYEE_NAME(B.SEND_TO) ASSIGNED_TO,
                   NVL(F.ID, 0) ID,
                   F.STATUS,
                   F.COMMENTS,
                   F.IS_SUBMIT
              FROM COMPLAINT_REVIEW_ASSESMENT A,
                   CUSTOMER_COMPLAINT B,
                   PRODUCT_INFO C,
                   NATURE_OF_COMPLAINT_INFO D,
                   MANUFACTURING_SITE_INFO E,
                   COMPLAINT_REVIEW F
             WHERE     A.IS_SUBMIT = 'Y'
                   AND A.COMPLAINT_NO = B.COMPLAINT_NO
                   AND B.PRODUCT_CODE = C.SKU_CODE(+)
                   AND B.NATURE_OF_COMPLAINT_CODE = D.NATURE_OF_COMPLAINT_CODE(+)
                   AND B.MANUFACTURING_SITE_CODE = E.MANUFACTURING_SITE_CODE(+)
                   AND A.COMPLAINT_NO = F.COMPLAINT_NO(+)
                   AND A.REVIEWED_BY = :param1
                   AND A.COMPLAINT_NO NOT IN (SELECT COMPLAINT_NO
                                                FROM COMPLAINT_REVIEW
                                               WHERE status <>
                                                        'Further Information Reuquired')
                   ORDER BY A.COMPLAINT_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId })));
        }

        public async Task<string> GetReview(string complaintNo)
        {
            var query = @"SELECT ID,
                   ENTRY_DATE,
                   COMPLAINT_NO,
                   TO_CHAR(START_DATE, 'DD/MM/YYYY') START_DATE,
                   TO_CHAR(END_DATE, 'DD/MM/YYYY') END_DATE,
                   COMMENTS,
                   STATUS,
                   IS_SUBMIT,
                   FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY,
                   SUBMIT_DATE,
                   TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') REVIEWED_DATE,
                   CASE
                      WHEN IS_SUBMIT = 'Y' THEN 'Submitted'
                      ELSE 'Draft'
                   END
                      COMPLAINT_STATUS
              FROM COMPLAINT_REVIEW
              WHERE COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { complaintNo })));
        }

        public async Task<string> GetReviewList(ReportParams model)
        {
            var query = @"SELECT D.ID, A.COMPLAINT_NO,
                   TO_CHAR(D.ENTRY_DATE, 'DD/MM/YYYY') ENTRY_DATE,
                   A.TITLE_OF_COMPLAINT,
                   C.NATURE_OF_COMPLAINT_NAME,
                   B.SKU_NAME PRODUCT_NAME,
                   A.COMPLAINT_RECEIVE_FROM,
                   COMPLAINT_RECEIVE_DATE,
                   D.IS_SUBMIT,
                   TO_CHAR(D.START_DATE, 'DD/MM/YYYY') START_DATE,
                   TO_CHAR(D.END_DATE, 'DD/MM/YYYY') END_DATE,
                   D.COMMENTS,
                   D.STATUS
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   COMPLAINT_REVIEW D
             WHERE     A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.PRODUCT_CODE = B.SKU_CODE(+)
                   AND D.COMPLAINT_NO = A.COMPLAINT_NO
                   AND D.REVIEWED_BY = :param1";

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

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { model.USER_ID })));
        }

        public async Task<string> GetInvestigator(string complaintNo)
        {
            var query = @"SELECT ID,
                   COMPLAINT_NO,
                   FN_EMPLOYEE_NAME(USER_ID) EMPLOYEE_NAME,
                   USER_ID,
                   INVESTIGATOR_TYPE,
                   FN_EMPLOYEE_DESIGNATION (USER_ID) DESIGNATION
              FROM COMPLAINT_INVESTIGATOR
             WHERE ACTIVE = 'Y' AND COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { complaintNo })));
        }

        public async Task Add(COMPLAINT_REVIEW model)
        {
            model.ID = GetLastId("COMPLAINT_REVIEW", "ID") + 1;
            model.ENTRY_DATE = DateTime.Now;

            _unitOfWork.Repository<COMPLAINT_REVIEW>()
                .Add(model);

            //investigator team
            var Id = GetLastId("COMPLAINT_INVESTIGATOR", "ID");
            foreach (var investigator in model.COMPLAINT_INVESTIGATORs)
            {
                investigator.ID = ++Id;
                investigator.ENTRY_DATE = DateTime.Now;
                investigator.COMPLAINT_NO = model.COMPLAINT_NO;
            }
            _unitOfWork.Repository<COMPLAINT_INVESTIGATOR>().AddRange(model.COMPLAINT_INVESTIGATORs.ToList());

            //attachment insert
            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>().AddRange(model.ATTACHMENTs.ToList());

            if (model.IS_SUBMIT == "Y" && model.STATUS == "Further Information Reuquired")
            {
                var assessmentRepo = _unitOfWork.Repository<COMPLAINT_REVIEW_ASSESMENT>();
                var assessment = await assessmentRepo
                    .Get(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                    .FirstOrDefaultAsync();

                assessment.IS_SUBMIT = "N";
                assessmentRepo.Edit(assessment);
                //send mail and notification
                await SendMailAndNotificationToAssessment(model);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(COMPLAINT_REVIEW model)
        {
            var oldReview = (await _commonService.GetDataTableAsyn(@"SELECT * FROM COMPLAINT_REVIEW WHERE COMPLAINT_NO = :param1", _commonService.AddParameter(new string[] { model.COMPLAINT_NO })))
                .ToList<COMPLAINT_REVIEW>()
                .FirstOrDefault();

            var oldInvestigators = (await _commonService.GetDataTableAsyn(@"SELECT * FROM COMPLAINT_INVESTIGATOR WHERE COMPLAINT_NO = :param1", _commonService.AddParameter(new string[] { model.COMPLAINT_NO }))).ToList<COMPLAINT_INVESTIGATOR>();

            var Id = GetLastId("COMPLAINT_INVESTIGATOR", "ID");

            foreach (var investigator in model.COMPLAINT_INVESTIGATORs)
            {
                if (investigator.ID == 0)
                {
                    //New investigator team
                    investigator.ID = ++Id;
                    investigator.ENTRY_DATE = DateTime.Now;
                    investigator.COMPLAINT_NO = model.COMPLAINT_NO;
                    investigator.ACTIVE = "Y";
                    _unitOfWork.Repository<COMPLAINT_INVESTIGATOR>().Add(investigator);
                }
                else
                {
                    investigator.ENTRY_DATE = DateTime.Now;
                    investigator.ACTIVE = "Y";

                    _unitOfWork.Repository<COMPLAINT_INVESTIGATOR>().Edit(investigator);
                }
            }

            List<COMPLAINT_INVESTIGATOR> difference = oldInvestigators
                .Where(p1 => !model.COMPLAINT_INVESTIGATORs.Any(p2 => p2.ID == p1.ID))
                .ToList();

            if (difference.Count > 0)
            {
                _unitOfWork.Repository<COMPLAINT_INVESTIGATOR>().RemoveRange(difference.ToList());
            }
            model.ENTRY_DATE = oldReview.ENTRY_DATE;
            _unitOfWork.Repository<COMPLAINT_REVIEW>().Edit(model);
            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>().AddRange(model.ATTACHMENTs.ToList());

            if (model.IS_SUBMIT == "Y" && model.STATUS == "Further Information Reuquired")
            {
                var assessmentRepo = _unitOfWork.Repository<COMPLAINT_REVIEW_ASSESMENT>();
                var assessment = await assessmentRepo
                    .Get(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                    .FirstOrDefaultAsync();

                assessment.IS_SUBMIT = "N";
                assessmentRepo.Edit(assessment);
            }

            await _unitOfWork.SaveChangesAsync();

            if (model.IS_SUBMIT == "Y")
            {
                if (model.STATUS == "Further Information Reuquired")
                {
                    await SendMailAndNotificationToAssessment(model);
                }
                else if (model.STATUS == "Close with Comments")
                {
                    await SendMailAndNotificationToRaiser(model);
                }
                else
                {
                    await SendMailAndNotification(model);
                }
            }
        }

        private async Task SendMailAndNotification(COMPLAINT_REVIEW model)
        {
            if (model.COMPLAINT_INVESTIGATORs != null && model.COMPLAINT_INVESTIGATORs.Count > 0)
            {
                // send email to HoQ members
                EmailConfiguration email = new EmailConfiguration();
                NOTIFICATION noti = new NOTIFICATION();

                foreach (var investigator in model.COMPLAINT_INVESTIGATORs)
                {
                    var emp = await _userService.FindAsync(Convert.ToInt32(investigator.USER_ID));
                    email.ToEmail += emp.EMAIL + ";";

                    noti.Viewers.Add(emp?.USER_ID.ToString());
                }

                var query = @"SELECT COMPLAINT_NO, TITLE_OF_COMPLAINT, FN_PRODUCT_NAME (PRODUCT_CODE) PRODUCT_NAME
                        FROM CUSTOMER_COMPLAINT WHERE COMPLAINT_NO = :param1";

                var data = (await _commonService.GetDataTableAsyn(query,
                    _commonService.AddParameter(new string[] { model.COMPLAINT_NO })))
                    .ToList<ComplaintVM>()
                    .FirstOrDefault();

                var title = data.COMPLAINT_NO + "( " + data.TITLE_OF_COMPLAINT + ")";
                email.Subject = "Complaint for Investigation; Complaint No: " + title;
                email.Body = MailContent.ComplaintReviewBody(title);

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
                noti.NOTIFICATION_TITLE = "You have a Complaint to Investigate";
                noti.NOTIFICATION_BODY = "Complaint for Investigation: " + title;
                noti.LINK = "/QMS/Investigation/Index";
                noti.NOTIFICATION_DATE = DateTime.Now;
                noti.COMPANY_ID = 1;
                noti.UNIT_ID = 1;
                noti.USER_ID = Convert.ToInt32(model.REVIEWED_BY);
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

        private async Task SendMailAndNotificationToRaiser(COMPLAINT_REVIEW model)
        {
            // send email to HoQ members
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
            email.Subject = "Complaint investigation has been Closed; Complaint No: " + title;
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
            noti.LINK = "/QMS/ComplaintReview/Index";
            noti.NOTIFICATION_DATE = DateTime.Now;
            noti.COMPANY_ID = 1;
            noti.UNIT_ID = 1;
            noti.USER_ID = Convert.ToInt32(model.REVIEWED_BY);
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

        private async Task SendMailAndNotificationToAssessment(COMPLAINT_REVIEW model)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var query = @"SELECT COMPLAINT_NO, TITLE_OF_COMPLAINT, FN_PRODUCT_NAME (PRODUCT_CODE) PRODUCT_NAME, SEND_TO
                        FROM CUSTOMER_COMPLAINT WHERE COMPLAINT_NO = :param1";

            var data = (await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { model.COMPLAINT_NO })))
                .ToList<ComplaintVM>()
                .FirstOrDefault();

            var user = await _userService.FindAsync(data.SEND_TO);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());

            var emailSet = new HashSet<string>(); // To store unique emails
            var viewersSet = new HashSet<string>(); // To store unique viewer IDs

            var complaintCcs = await _unitOfWork.Repository<CC_GROUP>()
                .Get(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                .ToListAsync();

            if (complaintCcs.Count > 0)
            {
                foreach (var item in complaintCcs)
                {
                    // Fetch EMAIL_GROUP_DTL entries linked to the group's MST_ID (Group_ID)
                    var groupDetails = await _unitOfWork.Repository<EMAIL_GROUP_DTL>()
                        .Get(dtl => dtl.MST_ID == item.GROUP_ID)
                        .ToListAsync();

                    if (groupDetails.Count > 0)
                    {
                        foreach (var detail in groupDetails)
                        {
                            // Find the user based on USER_ID
                            if (detail.USER_ID.HasValue) // Check if USER_ID is not null
                            {
                                var emp = await _userService.FindAsync(detail.USER_ID.Value); // Use .Value to get the non-nullable int
                                if (emp != null && !string.IsNullOrEmpty(emp.EMAIL))
                                {
                                    /*email.CC += emp.EMAIL + ";";
                                    noti.Viewers.Add(emp.USER_ID.ToString());*/
                                    emailSet.Add(emp.EMAIL); // Add email to the HashSet
                                    viewersSet.Add(emp.USER_ID.ToString());
                                }
                            }
                        }
                    }
                }
            }// Add unique emails to the email.CC string
            email.CC = string.Join(";", emailSet);

            // Add unique viewer IDs to the notification viewers
            foreach (var viewer in viewersSet)
            {
                noti.Viewers.Add(viewer);
            }

            var title = data.COMPLAINT_NO + "( " + data.TITLE_OF_COMPLAINT + ")";
            email.Subject = "Complaint for Assessment; Complaint No: " + title;
            email.Body = MailContent.ComplaintReviewReAssessmentBody(title, model.COMMENTS);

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
            noti.NOTIFICATION_TITLE = "You have a Complaint to Re-assessment";
            noti.NOTIFICATION_BODY = email.Subject;
            noti.LINK = "/QMS/InitialAssessment/ComplaintAssement";
            noti.NOTIFICATION_DATE = DateTime.Now;
            noti.COMPANY_ID = 1;
            noti.UNIT_ID = 1;
            noti.USER_ID = Convert.ToInt32(model.REVIEWED_BY);
            noti.STATUS = Status.Active;
            try
            {
                var newUsers =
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