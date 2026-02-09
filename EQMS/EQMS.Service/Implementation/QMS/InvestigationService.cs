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
    public class InvestigationService : BaseService<COMPLAINT_INVESTIGATION>, IInvestigationService
    {
        private readonly ICommonServices _commonService;
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IEmailService _emailService;
        private readonly ILogError _logger;
        private readonly IBaseService<USER_INFO> _userService;

        public InvestigationService(IUnitOfWork unitOfWork, IBaseService<USER_INFO> userService,
            ICommonServices commonservice, ILogError logError, IEmailService emailService,
            INotificationService notificationService)
            : base(unitOfWork, commonservice)
        {
            _commonService = commonservice;
            _unitOfWork = unitOfWork;
            _logger = logError;
            _emailService = emailService;
            _userService = userService;
            _notificationService = notificationService;
        }

        public async Task<string> GetComplaintList(string userId)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                   C.TITLE_OF_COMPLAINT,
                   'Initial Review' CAME_FROM,
                   B.INVESTIGATOR_TYPE,
                   --0 FUNCTIONAL_REVIEW_ID,
                   0 QUALITY_APPROVAL_ID,
                   FN_EMPLOYEE_NAME(C.SEND_TO) ASSIGNED_TO
              FROM COMPLAINT_REVIEW A, COMPLAINT_INVESTIGATOR B, CUSTOMER_COMPLAINT C
             WHERE     A.IS_SUBMIT = 'Y'
                   AND A.STATUS = 'Proceeding for Investigation'
                   AND A.COMPLAINT_NO = B.COMPLAINT_NO
                   AND A.COMPLAINT_NO = C.COMPLAINT_NO
                   AND B.USER_ID = :param1
                   AND A.COMPLAINT_NO NOT IN (SELECT COMPLAINT_NO
                                                FROM COMPLAINT_INVESTIGATION)
           
            UNION
            --FUNCTIONAL REVIEWER
            SELECT DISTINCT A.COMPLAINT_NO,
                   C.TITLE_OF_COMPLAINT,
                   'Functional Reviewer' CAME_FROM,
                   B.INVESTIGATOR_TYPE,
                   --A.ID FUNCTIONAL_REVIEW_ID,
                   0 QUALITY_APPROVAL_ID,
                   FN_EMPLOYEE_NAME(C.SEND_TO) ASSIGNED_TO
              FROM FUNCTIONAL_APPROVAL A, COMPLAINT_INVESTIGATOR B, CUSTOMER_COMPLAINT C
             WHERE     A.IS_SUBMIT = 'Y'
                   AND A.STATUS = 'Further Investigation'
                   AND A.COMPLAINT_NO = B.COMPLAINT_NO
                   AND A.COMPLAINT_NO = C.COMPLAINT_NO
                   AND B.USER_ID = :param1
                   AND A.COMPLAINT_NO NOT IN (SELECT NVL (COMPLAINT_NO, 0)
                                                FROM COMPLAINT_INVESTIGATION
                                               WHERE IS_SUBMIT = 'Y')
            UNION
            --QUALITY REVIEWER
            SELECT A.COMPLAINT_NO,
                   C.TITLE_OF_COMPLAINT,
                   'Quality Approver' CAME_FROM,
                   B.INVESTIGATOR_TYPE,
                   --0 FUNCTIONAL_REVIEW_ID,
                   A.ID QUALITY_APPROVAL_ID,
                   FN_EMPLOYEE_NAME(C.SEND_TO) ASSIGNED_TO
              FROM QUALITY_APROVAL A, COMPLAINT_INVESTIGATOR B, CUSTOMER_COMPLAINT C
             WHERE     A.IS_SUBMIT = 'Y'
                   AND A.STATUS = 'Further Investigation'
                   AND A.COMPLAINT_NO = B.COMPLAINT_NO
                   AND A.COMPLAINT_NO = C.COMPLAINT_NO
                   AND B.USER_ID = :param1
                   AND A.COMPLAINT_NO NOT IN (SELECT NVL (COMPLAINT_NO, 0)
                                                FROM COMPLAINT_INVESTIGATION
                                               WHERE IS_SUBMIT = 'Y')
                ORDER BY COMPLAINT_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { userId })));
        }

        public async Task<string> GetInvestigationList(ReportParams model)
        {
            var query = @"SELECT G.ID,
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
                   FN_EMPLOYEE_NAME (F.ASSESMENT_BY) ASSESMENT_BY,
                   FN_EMPLOYEE_NAME (F.REVIEWED_BY) REVIEWED_BY,
                   F.COMPLAINT_CATEGORY,
                   F.ASSESMENT_COMMENT,
                   F.IMMEDIATE_ACTION,
                   F.ASSESMENT_COMMENT,
                   TO_CHAR(F.ENTRY_DATE, 'DD/MM/YYYY') ASSESMENT_DATE,
                   FN_EMPLOYEE_NAME (A.RAISE_BY) RAISE_BY,
                   E.INVESTIGATOR_TYPE,
                   G.IS_SUBMIT,
                   TO_CHAR(G.ENTRY_DATE, 'DD/MM/YYYY') ENTRY_DATE,
                   NVL(REINVESTIGATION_FROM, 'NEW') INVESTIGATION_TYPE,
                   FN_EMPLOYEE_NAME(A.SEND_TO) ASSIGNED_TO
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   MANUFACTURING_SITE_INFO D,
                   COMPLAINT_INVESTIGATOR E,
                   COMPLAINT_REVIEW_ASSESMENT F,
                   COMPLAINT_INVESTIGATION G
             WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                   AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                   AND A.COMPLAINT_NO = E.COMPLAINT_NO
                   AND F.COMPLAINT_NO = A.COMPLAINT_NO
                   AND G.COMPLAINT_NO = A.COMPLAINT_NO
                   AND E.ACTIVE = 'Y'
                   AND E.USER_ID = :param1";

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (G.ENTRY_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (G.ENTRY_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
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
                query += " AND G.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY COMPLAINT_NO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { model.USER_ID })));
        }

        public async Task<string> GetComplaintDetails(string compaintNo)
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
                   F.COMPLAINT_NO,
                   F.COMMENTS,
                   F.STATUS,
                   F.ASSESMENT_COMMENT,
                   FN_EMPLOYEE_NAME(A.RAISE_BY) RAISE_BY,
                   FN_EMPLOYEE_NAME(F.ASSESMENT_BY) ASSESMENT_BY,
                   FN_EMPLOYEE_NAME(F.REVIEWED_BY) REVIEWED_BY,
                   FN_EMPLOYEE_NAME(A.SEND_TO) ASSIGNED_TO,
                   F.IMMEDIATE_ACTION,
                   F.COMPLAINT_CATEGORY,
                   TO_CHAR(F.ENTRY_DATE, 'DD/MM/YYYY') ASSESMENT_DATE
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   MANUFACTURING_SITE_INFO D,
                   COMPLAINT_REVIEW_ASSESMENT F
             WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                   AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                   AND F.COMPLAINT_NO = A.COMPLAINT_NO
                   AND F.IS_SUBMIT = 'Y'
                   AND A.COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { compaintNo })));
        }

        public async Task<string> GetInvestigationDetails(string complaintNo)
        {
            var query = @"SELECT ID,
                   TO_CHAR(ENTRY_DATE, 'DD/MM/YYYY') INVESTIGATION_DATE,
                   COMPLAINT_NO,
                   INVESTIGATION_DETAILS,
                   ROOT_CAUSE,
                   FN_EMPLOYEE_NAME(INVESTIGATED_BY) INVESTIGATED_BY,
                   IS_SUBMIT,
                   SUBMIT_DATE,
                   INVESTIGATION_RESULT,
                   RISK_ASSESSMENT
              FROM COMPLAINT_INVESTIGATION
             WHERE COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { complaintNo })));
        }

        public async Task<string> GetInvestigation(string complaintNo)
        {
            var query = @"SELECT ID,
                   TO_CHAR (ENTRY_DATE, 'DD/MM/YYYY') INVESTIGATION_DATE,
                   COMPLAINT_NO,
                   INVESTIGATION_DETAILS,
                   ROOT_CAUSE,
                   CORRECTIVE_ACTION,
                   PREVENTIVE_ACTION,
                   CA_TARGET_DATE,
                   FN_EMPLOYEE_NAME (INVESTIGATED_BY) INVESTIGATED_BY,
                   IS_SUBMIT,
                   CA_RESPONSIBILITY,
                   SUBMIT_DATE,
                   PA_TARGET_DATE,
                   PA_RESPONSIBILITY,
                   INVESTIGATION_RESULT,
                   RISK_ASSESSMENT,
                   CASE
                      WHEN IS_SUBMIT = 'Y' THEN 'Submitted'
                      ELSE 'Draft'
                   END COMPLAINT_STATUS
              FROM COMPLAINT_INVESTIGATION
             WHERE     COMPLAINT_NO = :param1
                   AND ID = (SELECT MAX (ID)
                               FROM COMPLAINT_INVESTIGATION
                              WHERE COMPLAINT_NO = :param1)";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { complaintNo })));
        }

        public async Task Add(COMPLAINT_INVESTIGATION model)
        {
            model.ID = GetLastId("COMPLAINT_INVESTIGATION", "ID") + 1;

            //if (model.REVIEW_INVESTIGATION_ID == 0) model.REVIEW_INVESTIGATION_ID = null;
            //model.ATTACHMENTs?.ForEach(e => e.INVESTIGATION_ID = model.ID);

            var capaId = GetLastId("CA_PA", "ID");
            foreach (var item in model.CA_PAs)
            {
                item.ID = ++capaId;
                item.INVESTIGATION_ID = model.ID;
                item.COMPLAINT_NO = model.COMPLAINT_NO;
            }

            var approvalId = GetLastId("FUNCTIONAL_APPROVER", "ID");
            foreach (var item in model.FUNCTIONAL_APPROVERs)
            {
                item.ID = ++approvalId;
                item.COMPLAINT_NO = model.COMPLAINT_NO;
                item.INVESTIGATION_ID = model.ID;
                item.ENTRY_DATE = DateTime.Now;
            }

            var functionalApprovalId = GetLastId("QUALITY_APPROVER", "ID");
            foreach (var item in model.QUALITY_APPROVERs)
            {
                item.ID = ++functionalApprovalId;
                item.COMPLAINT_NO = model.COMPLAINT_NO;
                item.INVESTIGATION_ID = model.ID;
                item.ENTRY_DATE = DateTime.Now;
            }

            _unitOfWork.Repository<COMPLAINT_INVESTIGATION>().Add(model);

            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>().AddRange(model.ATTACHMENTs);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(COMPLAINT_INVESTIGATION model)
        {
            //if (model.REVIEW_INVESTIGATION_ID == 0) model.REVIEW_INVESTIGATION_ID = null;
            //model.ATTACHMENTs?.ForEach(e => e.INVESTIGATION_ID = model.ID);

            //attachment
            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>().AddRange(model.ATTACHMENTs);

            //approval
            var repo = _unitOfWork.Repository<FUNCTIONAL_APPROVER>();

            var garbage = await repo.Get(e => e.COMPLAINT_NO == model.COMPLAINT_NO
                && e.INVESTIGATION_ID == model.ID).ToListAsync();
            repo.RemoveRange(garbage);

            var approvalId = GetLastId("FUNCTIONAL_APPROVER", "ID");
            foreach (var item in model.FUNCTIONAL_APPROVERs)
            {
                item.ID = ++approvalId;
                item.COMPLAINT_NO = model.COMPLAINT_NO;
                item.INVESTIGATION_ID = model.ID;
                item.ENTRY_DATE = DateTime.Now;
            }

            repo.AddRange(model.FUNCTIONAL_APPROVERs.ToList());

            // FUNCTIONAL APPROVER
            var funcApproverRepo = _unitOfWork.Repository<QUALITY_APPROVER>();

            var garbage2 = await funcApproverRepo.Get(e => e.COMPLAINT_NO == model.COMPLAINT_NO
                && e.INVESTIGATION_ID == model.ID).ToListAsync();
            funcApproverRepo.RemoveRange(garbage2);

            var funcApprovalId = GetLastId("QUALITY_APPROVER", "ID");
            foreach (var item in model.QUALITY_APPROVERs)
            {
                item.ID = ++funcApprovalId;
                item.COMPLAINT_NO = model.COMPLAINT_NO;
                item.ENTRY_DATE = DateTime.Now;
                item.INVESTIGATION_ID = model.ID;
            }

            funcApproverRepo.AddRange(model.QUALITY_APPROVERs.ToList());


            //ca_pa
            var capaRepo = _unitOfWork.Repository<CA_PA>();
            var capaId = GetLastId("CA_PA", "ID");

            foreach (var item in model.CA_PAs)
            {
                if (item.ID == 0)
                {
                    item.ID = ++capaId;
                    item.COMPLAINT_NO = model.COMPLAINT_NO;
                    item.INVESTIGATION_ID = model.ID;
                    capaRepo.Add(item);
                }
                else
                {
                    var capa = await capaRepo.Get(e => e.ID == item.ID)
                        .FirstOrDefaultAsync();

                    capa.ACTION = item.ACTION;
                    capa.RESPONSIBILITY = item.RESPONSIBILITY;
                    capa.TARGET_DATE = item.TARGET_DATE;
                    capaRepo.Edit(capa);
                }
            }

            var capaGarbage = (await capaRepo.Get(e => e.COMPLAINT_NO == model.COMPLAINT_NO
                        && e.INVESTIGATION_ID == model.ID)
                    .ToListAsync()).Where(e => !model.CA_PAs.Any(p => p.ID == e.ID)).ToList();

            capaRepo.RemoveRange(capaGarbage);

            //investigation
            model.ENTRY_DATE = base.Get().Where(e => e.ID == model.ID)
                .Select(e => e.ENTRY_DATE).FirstOrDefault();

            _unitOfWork.Repository<COMPLAINT_INVESTIGATION>().Edit(model);

            // if it's come for further investigation then the old review_investigation needs to be open for edit.
            // that's why old_review_investigation.is_submit shoud be "n" to make it draft.

            var oldItems = await _unitOfWork.Repository<FUNCTIONAL_APPROVAL>().Get()
                .Where(e => e.COMPLAINT_NO == model.COMPLAINT_NO)
                .ToListAsync();

            if (oldItems != null)
            {
                foreach(var item in oldItems)
                {
                    item.IS_SUBMIT = "N";
                }
                _unitOfWork.Repository<FUNCTIONAL_APPROVAL>().UpdateRange(oldItems);
            }

            await _unitOfWork.SaveChangesAsync();

            if (model.IS_SUBMIT == "Y") await SendMailAndNotification(model);
        }

        private async Task SendMailAndNotification(COMPLAINT_INVESTIGATION model)
        {
            var userIds = model.FUNCTIONAL_APPROVERs.Select(e => e.USER_ID).ToList();
            if (userIds.Count > 0)
            {
                // send email to HoQ members
                EmailConfiguration email = new EmailConfiguration();
                NOTIFICATION noti = new NOTIFICATION();

                email.ToEmail = "";
                foreach (var userId in userIds)
                {
                    var user = await _userService.FindAsync(userId);
                    email.ToEmail += user?.EMAIL + ";";

                    noti.Viewers.Add(userId.ToString());
                }

                email.ToEmail = email.ToEmail[..^1];

                var query = @"SELECT COMPLAINT_NO, TITLE_OF_COMPLAINT, FN_PRODUCT_NAME (PRODUCT_CODE) PRODUCT_NAME
                        FROM CUSTOMER_COMPLAINT WHERE COMPLAINT_NO = :param1";

                var data = (await _commonService.GetDataTableAsyn(query,
                    _commonService.AddParameter(new string[] { model.COMPLAINT_NO })))
                    .ToList<ComplaintVM>()
                    .FirstOrDefault();

                var title = data.COMPLAINT_NO + "( " + data.TITLE_OF_COMPLAINT + ")";

                email.Subject = "You have to review a Compaint investigation; Complaint No: " + title; ;
                email.Body = MailContent.InvestigationBody(title);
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
                noti.NOTIFICATION_TITLE = "Investigation for Compaint No: " + model.COMPLAINT_NO;
                noti.NOTIFICATION_BODY =  "Complaint for approval: "+title;
                noti.LINK = "/QMS/FunctionalApproval/Index";
                noti.NOTIFICATION_DATE = DateTime.Now;
                noti.COMPANY_ID = 1;
                noti.UNIT_ID = 1;
                noti.USER_ID = Convert.ToInt32(model.INVESTIGATED_BY);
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

        public async Task<string> GetFunctionalApprover(string id)
        {
            var query = @"SELECT COMPLAINT_NO,
                   INVESTIGATION_ID,
                   USER_ID,
                   ENTRY_DATE,
                   REVIEWER_TYPE
              FROM FUNCTIONAL_APPROVER
             WHERE INVESTIGATION_ID = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { id })));
        }

        public async Task<string> GetQualityApprover(string id)
        {
            var query = @"SELECT COMPLAINT_NO,
                   INVESTIGATION_ID,
                   USER_ID,
                   ENTRY_DATE,
                   REVIEWER_TYPE
              FROM QUALITY_APPROVER
             WHERE INVESTIGATION_ID = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { id })));
        }

        public async Task<string> GetCapa(string id)
        {
            var query = @"SELECT ROWNUM ROW_NO,
                   ID,
                   COMPLAINT_NO,
                   INVESTIGATION_ID,
                   ACTION,
                   RESPONSIBILITY,
                   FN_EMPLOYEE_NAME(RESPONSIBILITY) RESPONSIBILITY_NAME,
                   TO_CHAR(TARGET_DATE, 'DD/MM/YYYY') TARGET_DATE,
                   TYPE,
                   STATUS,
                   REVIEW_COMMENT,
                   TO_CHAR(CLOSER_DATE, 'DD/MM/YYYY') CLOSER_DATE,
                   REMARKS,
                   TO_CHAR(UPDATED_DATE, 'DD/MM/YYYY') UPDATED_DATE,
                   FN_EMPLOYEE_NAME(UPDATED_BY) UPDATED_BY_NAME,
                   IS_SUBMIT
              FROM CA_PA
             WHERE INVESTIGATION_ID = :param1
             ORDER BY TYPE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { id })));
        }
    }
}