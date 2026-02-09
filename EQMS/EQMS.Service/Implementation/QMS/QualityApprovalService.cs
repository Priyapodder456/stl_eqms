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
    public class QualityApprovalService : BaseService<QUALITY_APROVAL>, IQualityApprovalService
    {
        private readonly ICommonServices _commonService;

        private readonly INotificationService _notificationService;
        private readonly IEmailService _emailService;
        private readonly ILogError _logger;
        private readonly IBaseService<USER_INFO> _userService;
        private readonly IUnitOfWork _unitOfWork;
        public QualityApprovalService(IUnitOfWork unitOfWork, IBaseService<USER_INFO> userService,
            ICommonServices commonservice, ILogError logError, IEmailService emailService,
            INotificationService notificationService) : base(unitOfWork, commonservice)
        {
            _commonService = commonservice;
            _notificationService = notificationService;
            _emailService = emailService;
            _userService = userService;
            _logger = logError;
            _unitOfWork = unitOfWork;
        }

        public async Task<string> GetComplaintList(string userId)
        {
            var query = @"SELECT DISTINCT
                     A.COMPLAINT_NO,
                     TO_CHAR (A.COMPLAINT_DATE, 'DD/MM/YYYY') COMPLAINT_DATE,
                     A.TITLE_OF_COMPLAINT,
                     TO_CHAR (A.COMPLAINT_RECEIVE_DATE, 'DD/MM/YYYY')
                        COMPLAINT_RECEIVE_DATE,
                     PRODUCT_CODE,
                     B.SKU_NAME PRODUCT_NAME,
                     B.PACK_SIZE,
                     A.BATCH_NO,
                     A.COMPLAINT_RECEIVE_FROM,
                     A.COMPLAINT_DETAILS,
                     C.NATURE_OF_COMPLAINT_NAME NATURE_OF_COMPLAINT,
                     D.MANUFACTURING_SITE_NAME MANUFACTURING_SITE,
                     F.COMMENTS,
                     F.STATUS,
                     E.REVIEWER_TYPE,
                     FN_EMPLOYEE_NAME (A.RAISE_BY) RAISE_BY,
                     FN_EMPLOYEE_NAME (A.SEND_TO) ASSIGNED_TO,
                     FN_EMPLOYEE_NAME (F.ASSESMENT_BY) ASSESMENT_BY,
                     FN_EMPLOYEE_NAME (F.REVIEWED_BY) REVIEWED_BY
                FROM CUSTOMER_COMPLAINT A,
                     PRODUCT_INFO B,
                     NATURE_OF_COMPLAINT_INFO C,
                     MANUFACTURING_SITE_INFO D,
                     QUALITY_APPROVER E,
                     COMPLAINT_REVIEW_ASSESMENT F,
                     FUNCTIONAL_APPROVAL G,
                     FUNCTIONAL_APPROVER H,
                     COMPLAINT_INVESTIGATION I
               WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                     AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                     AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                     AND A.COMPLAINT_NO = E.COMPLAINT_NO
                     AND F.COMPLAINT_NO = A.COMPLAINT_NO
                     AND G.IS_SUBMIT = 'Y'
                     AND G.COMPLAINT_NO = E.COMPLAINT_NO
                     AND A.COMPLAINT_NO = I.COMPLAINT_NO
                     AND I.IS_SUBMIT = 'Y'
                     AND (SELECT COUNT (*)
                            FROM FUNCTIONAL_APPROVER
                           WHERE COMPLAINT_NO = G.COMPLAINT_NO AND REVIEWER_TYPE = 'Lead') =
                            (SELECT COUNT (*)
                               FROM FUNCTIONAL_APPROVAL
                              WHERE     COMPLAINT_NO = G.COMPLAINT_NO
                                    AND STATUS = 'Approved'
                                    AND IS_SUBMIT = 'Y')
                     AND E.USER_ID = :param1
                     AND E.COMPLAINT_NO NOT IN
                            (SELECT COMPLAINT_NO
                               FROM QUALITY_APROVAL
                              WHERE STATUS = 'Approved' AND IS_SUBMIT = 'Y')
            ORDER BY A.COMPLAINT_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId })));
        }

        public async Task<string> GetList(ReportParams model)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                   TO_CHAR (A.COMPLAINT_DATE, 'DD/MM/YYYY') COMPLAINT_DATE,
                   A.TITLE_OF_COMPLAINT,
                   TO_CHAR (A.COMPLAINT_RECEIVE_DATE, 'DD/MM/YYYY')
                      COMPLAINT_RECEIVE_DATE,
                  TO_CHAR (E.ENTRY_DATE, 'DD/MM/YYYY')
                      ENTRY_DATE,
                   PRODUCT_CODE,
                   B.SKU_NAME PRODUCT_NAME,
                   B.PACK_SIZE,
                   A.BATCH_NO,
                   A.COMPLAINT_RECEIVE_FROM,
                   A.COMPLAINT_DETAILS,
                   C.NATURE_OF_COMPLAINT_NAME NATURE_OF_COMPLAINT,
                   D.MANUFACTURING_SITE_NAME MANUFACTURING_SITE,
                   FN_EMPLOYEE_NAME(A.RAISE_BY) RAISE_BY,
                   FN_EMPLOYEE_NAME(A.SEND_TO) ASSIGNED_TO,
                   E.COMMENTS,
                   E.STATUS,
                   E.ID,
                   E.IS_SUBMIT,
                   F.REVIEWER_TYPE
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   MANUFACTURING_SITE_INFO D,
                   QUALITY_APROVAL E,
                   QUALITY_APPROVER F
             WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                   AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                   AND A.COMPLAINT_NO = E.COMPLAINT_NO
                   AND F.COMPLAINT_NO = A.COMPLAINT_NO
                   AND E.COMPLAINT_NO = F.COMPLAINT_NO
                   AND E.REVIEWED_BY = :param1
                   AND F.USER_ID = :param1";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (E.ENTRY_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (E.ENTRY_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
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
                query += " AND E.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY COMPLAINT_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { model.USER_ID })));
        }


        public async Task Update(QUALITY_APROVAL model)
        {
            if (model.STATUS != "Approved" && model.IS_SUBMIT == "Y")
            {
                var item = await _unitOfWork.Repository<COMPLAINT_INVESTIGATION>().Get()
                    .Where(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                    .FirstOrDefaultAsync();

                item.IS_SUBMIT = "N";
                item.REINVESTIGATION_FROM = "Quality Approval";
            }

            await base.UpdateAsync(model);
            if (model.IS_SUBMIT == "Y")
                await SendMailAndNotification(model);
        }

        public async Task SendMailAndNotification(QUALITY_APROVAL model)
        {
            EmailConfiguration email = new();
            NOTIFICATION noti = new();
            email.ToEmail = "";

            noti.NOTIFICATION_POLICY_ID = 1;
            noti.NOTIFICATION_DATE = DateTime.Now;
            noti.COMPANY_ID = 1;
            noti.UNIT_ID = 1;
            noti.USER_ID = Convert.ToInt32(model.REVIEWED_BY);
            noti.STATUS = Status.Active;

            var query = @"SELECT COMPLAINT_NO, TITLE_OF_COMPLAINT, FN_PRODUCT_NAME (PRODUCT_CODE) PRODUCT_NAME
                        FROM CUSTOMER_COMPLAINT WHERE COMPLAINT_NO = :param1";

            var data = (await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { model.COMPLAINT_NO })))
                .ToList<ComplaintVM>()
                .FirstOrDefault();

            if (model.STATUS == "Further Investigation")
            {
                //maill to: investigators
                var sql = @"SELECT * FROM COMPLAINT_INVESTIGATOR WHERE COMPLAINT_NO = :param1";
                var investigators = (await _commonService.GetDataTableAsyn(sql,
                        _commonService.AddParameter(new string[] { model.COMPLAINT_NO })))
                        .ToList<COMPLAINT_INVESTIGATOR>();

                foreach (var investigator in investigators)
                {
                    var user = await _userService.FindAsync((int)investigator.USER_ID);
                    email.ToEmail += user?.EMAIL + ";";

                    noti.Viewers.Add(investigator.USER_ID.ToString());
                }

                email.ToEmail = email.ToEmail[..^1];

                var title = data.COMPLAINT_NO + "( " + data.TITLE_OF_COMPLAINT + ")";

                email.Subject = "Need further investigation came from Quality approver of investigation; Complaint No: " + title; ;
                email.Body = MailContent.InvestigationBody(title);

                noti.NOTIFICATION_TITLE = email.Subject;
                noti.NOTIFICATION_BODY = model.COMMENTS + "<br/>";
                noti.LINK = "/QMS/Investigation/Index";
            }
            else
            {
                var responsibles = await _unitOfWork.Repository<CA_PA>().Get()
                    .Where(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                    .Select(e => e.RESPONSIBILITY)
                    .Distinct()
                    .ToListAsync();

                foreach (var item in responsibles)
                {
                    var user = await _userService.FindAsync((int)item);
                    email.ToEmail += user?.EMAIL + ";";

                    noti.Viewers.Add(item.ToString());
                }

                if (!string.IsNullOrEmpty(email.ToEmail))
                {
                    email.ToEmail = email.ToEmail[..^1];
                }
                
                var title = data.COMPLAINT_NO + "( " + data.TITLE_OF_COMPLAINT + ")";

                email.Subject = "You have been assigned to a Corrective action or Preventive Action Status; Complaint No: " + title; ;
                email.Body = MailContent.CapaResponsible(title);

                noti.NOTIFICATION_TITLE = email.Subject;
                noti.NOTIFICATION_BODY = email.Subject;
                noti.LINK = "/QMS/CapaStatus/Index";

                // mail to investigator
                var leadInvestigorID = await _unitOfWork.Repository<COMPLAINT_INVESTIGATOR>().Get()
                    .Where(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                    .Select(e => e.USER_ID)
                    .FirstOrDefaultAsync();

                EmailConfiguration email2 = new();
                NOTIFICATION noti2 = new();
                noti2.NOTIFICATION_POLICY_ID = 1;
                noti2.NOTIFICATION_DATE = DateTime.Now;
                noti2.COMPANY_ID = 1;
                noti2.UNIT_ID = 1;
                noti2.USER_ID = Convert.ToInt32(leadInvestigorID);
                noti2.STATUS = Status.Active;


                var investigator = await _userService.FindAsync((int)leadInvestigorID);
                email2.ToEmail = investigator.EMAIL;
                email2.Subject = "Need to update CAPA Status; Complaint No: " + model.COMPLAINT_NO;
                email2.Body = MailContent.CapaStatusUpdate(title);

                noti2.NOTIFICATION_TITLE = email2.Subject;
                noti2.NOTIFICATION_BODY = email2.Subject;
                noti2.LINK = "/QMS/CapaStatus/Index";

                try
                {
                    await _emailService.SendEmailAsync(email2);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    throw new Exception("Cannot not send mail to Investigator");
                }

                try
                {
                    await _notificationService.AddOrUpdateNotification(noti2);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    throw new Exception("Cannot send Notification to Investigator");
                }
            }


            try
            {
                if (!string.IsNullOrEmpty(email.ToEmail))
                {
                    await _emailService.SendEmailAsync(email);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                throw new Exception("Cannot not send mail");
            }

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

        public async Task<string> GetQualityApproval(string complaintNo)
        {
            var query = @"SELECT ID,
                   TO_CHAR (ENTRY_DATE, 'DD/MM/YYYY') REVIEWED_DATE,
                   COMPLAINT_NO,
                   COMMENTS,
                   STATUS,
                   FN_EMPLOYEE_NAME (REVIEWED_BY) REVIEWED_BY,
                   IS_SUBMIT,
                   CASE
                      WHEN IS_SUBMIT = 'Y' THEN 'Submitted'
                      ELSE 'Draft'
                   END COMPLAINT_STATUS
              FROM QUALITY_APROVAL
             WHERE COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] {
                    complaintNo
                })));
        }
    }
}