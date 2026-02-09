using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels.QMS;
using EQMS.Repository;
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
    public class FunctionalApprovalService : BaseService<FUNCTIONAL_APPROVAL>, IFunctionalApprovalService
    {
        private readonly ICommonServices _commonService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<FUNCTIONAL_APPROVAL> _service;
        private readonly INotificationService _notificationService;
        private readonly IEmailService _emailService;
        private readonly ILogError _logger;
        private readonly IBaseService<USER_INFO> _userService;

        public FunctionalApprovalService(IUnitOfWork unitOfWork, IBaseService<USER_INFO> userService,
            ICommonServices commonService, ILogError logError, IEmailService emailService,
            INotificationService notificationService)
            : base(unitOfWork, commonService)
        {
            _commonService = commonService;
            _unitOfWork = unitOfWork;
            _logger = logError;
            _emailService = emailService;
            _userService = userService;
            _notificationService = notificationService;
            _service = _unitOfWork.Repository<FUNCTIONAL_APPROVAL>();
        }

        public async Task<string> GetComplaintsForApproval(string userId)
        {
            var query = @"SELECT A.COMPLAINT_NO,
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
                     FN_EMPLOYEE_NAME (A.RAISE_BY) RAISE_BY,
                     FN_EMPLOYEE_NAME (A.SEND_TO) ASSIGNED_TO,
                     E.REVIEWER_TYPE,
                     E.USER_ID
                FROM CUSTOMER_COMPLAINT A,
                     PRODUCT_INFO B,
                     NATURE_OF_COMPLAINT_INFO C,
                     MANUFACTURING_SITE_INFO D,
                     FUNCTIONAL_APPROVER E,
                     COMPLAINT_INVESTIGATION H
               WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                     AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                     AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                     AND A.COMPLAINT_NO = E.COMPLAINT_NO
                     AND E.COMPLAINT_NO = H.COMPLAINT_NO
                     AND H.COMPLAINT_NO = A.COMPLAINT_NO
                     AND A.COMPLAINT_NO NOT IN
                            (SELECT COMPLAINT_NO
                               FROM QUALITY_APROVAL Q
                              WHERE     A.COMPLAINT_NO = Q.COMPLAINT_NO
                                    AND Q.STATUS = 'Approved')
                     AND H.IS_SUBMIT = 'Y'
                     AND E.USER_ID = :param1
                     AND (A.COMPLAINT_NO, E.USER_ID) NOT IN
                            (SELECT COMPLAINT_NO, REVIEWED_BY
                               FROM FUNCTIONAL_APPROVAL
                              WHERE IS_SUBMIT = 'Y')
            ORDER BY A.COMPLAINT_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId })));
        }

        public async Task<string> GetApprovalList(ReportParams model)
        {
            var query = @"SELECT A.COMPLAINT_NO,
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
                   FN_EMPLOYEE_NAME(A.RAISE_BY) RAISE_BY,
                   FN_EMPLOYEE_NAME(A.SEND_TO) ASSIGNED_TO,
                   E.COMMENTS,
                   E.STATUS,
                   E.ID,
                   E.IS_SUBMIT,
                   TO_CHAR (E.ENTRY_DATE, 'DD/MM/YYYY') ENTRY_DATE,
                   FN_EMPLOYEE_NAME(E.REVIEWED_BY) REVIEWED_BY_NAME,
                   F.REVIEWER_TYPE
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   MANUFACTURING_SITE_INFO D,
                   FUNCTIONAL_APPROVAL E,
                   FUNCTIONAL_APPROVER F
             WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                   AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                   AND A.COMPLAINT_NO = E.COMPLAINT_NO
                   AND E.COMPLAINT_NO = F.COMPLAINT_NO
                   AND E.REVIEWED_BY = F.USER_ID
                   AND E.REVIEWED_BY = :param1";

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

        public async Task Add(FUNCTIONAL_APPROVAL model)
        {
            model.ID = GetLastId("FUNCTIONAL_APPROVAL", "ID") + 1;
            _service.Add(model);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(FUNCTIONAL_APPROVAL model)
        {
            //investigation
            model.ENTRY_DATE = base.Get().Where(e => e.ID == model.ID)
                .Select(e => e.ENTRY_DATE).FirstOrDefault();

            _service.Edit(model);

            //investigation
            if (model.STATUS != "Approved" && model.IS_SUBMIT == "Y")
            {
                var item = await _unitOfWork.Repository<COMPLAINT_INVESTIGATION>().Get()
                    .Where(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                    .FirstOrDefaultAsync();

                item.IS_SUBMIT = "N";
                item.REINVESTIGATION_FROM = "Functional Approval";
            }
            else
            {
                //if all of fucntional approval has been approved and if quality approval exits,
                //then make is_submit = n for quality_approval

                var isAllApproved = !_service.Get().Any(e => e.COMPLAINT_NO == model.COMPLAINT_NO
                        && e.STATUS == "Further Investigation");

                if (isAllApproved)
                {
                    var quality = await _unitOfWork.Repository<QUALITY_APROVAL>().Get()
                        .Where(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                        .FirstOrDefaultAsync();
                    if (quality != null)
                    {
                        quality.IS_SUBMIT = "N";
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync();

            if (model.IS_SUBMIT == "Y") await SendMailAndNotification(model);
        }

        public async Task SendMailAndNotification(FUNCTIONAL_APPROVAL model)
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

            if (model.STATUS == "Approved")
            {
                var countApprove = _unitOfWork.Repository<FUNCTIONAL_APPROVAL>().Get()
                    .Where(e => e.COMPLAINT_NO == model.COMPLAINT_NO && e.STATUS == "Approved")
                    .Count();
                var countApprover = _unitOfWork.Repository<FUNCTIONAL_APPROVER>().Get()
                    .Where(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                    .Count();

                if(countApprove == countApprover)
                {
                    var userIds = _unitOfWork.Repository<QUALITY_APPROVER>().Get()
                    .Where(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                    .Select(e => e.USER_ID).ToList();

                    if (userIds.Count > 0)
                    {
                        foreach (var userId in userIds)
                        {
                            var user = await _userService.FindAsync(userId);
                            email.ToEmail += user?.EMAIL + ";";

                            noti.Viewers.Add(userId.ToString());
                        }

                        email.ToEmail = email.ToEmail[..^1];

                        var title = data.COMPLAINT_NO + "( " + data.TITLE_OF_COMPLAINT + ")";

                        email.Subject = "Need Quality Approval for an Investigation; Complaint No: " + title; ;
                        email.Body = MailContent.FunctionalApprovalBody(title);

                        noti.NOTIFICATION_TITLE = email.Subject;
                        noti.NOTIFICATION_BODY = model.COMMENTS + "<br/>";
                        noti.LINK = "/QMS/QualityApproval/Index";
                    }
                }
            }
            else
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

                email.Subject = "Need further investigation came from functional approver of investigation; Complaint No: " + title; ;
                email.Body = MailContent.InvestigationBody(title);

                noti.NOTIFICATION_TITLE = email.Subject;
                noti.NOTIFICATION_BODY = model.COMMENTS + "<br/>";
                noti.LINK = "/QMS/Investigation/Index";

            }

            try
            {
                await _emailService.SendEmailAsync(email);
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

        public async Task<string> GetFunctionalApproval(string complainNo)
        {
            var query = @"SELECT ID,
                   TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') REVIEWED_DATE,
                   COMPLAINT_NO,
                   COMMENTS,
                   STATUS,
                   FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY_NAME,
                   IS_SUBMIT,
                   REVIEWED_BY
              FROM FUNCTIONAL_APPROVAL
              WHERE COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                    _commonService.AddParameter(new string[] { complainNo })));
        }

        public async Task<string> GetLastFunctionalApproval(string complainNo)
        {
            var query = @"SELECT ID,
                   TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') REVIEWED_DATE,
                   COMPLAINT_NO,
                   COMMENTS,
                   STATUS,
                   FN_EMPLOYEE_NAME(REVIEWED_BY) REVIEWED_BY,
                   IS_SUBMIT,
                   CASE
                      WHEN IS_SUBMIT = 'Y' THEN 'Submitted'
                      ELSE 'Draft'
                   END COMPLAINT_STATUS
              FROM FUNCTIONAL_APPROVAL
              WHERE COMPLAINT_NO = :param1
                AND ID = (SELECT MAX (ID)
                   FROM FUNCTIONAL_APPROVAL
                  WHERE COMPLAINT_NO = :param1)";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                    _commonService.AddParameter(new string[] { complainNo })));
        }
    }
}