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
    public class ImplementationService : BaseService<CC_IMPLEMENTATION>, IImplementationService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;
        public ImplementationService(IUnitOfWork unitOfWork, ICommonServices commonService, IEmailService emailService, IBaseService<USER_INFO> userService, INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }
        public async Task<string> GetPlanApprovalList(string userId)
        {
            var query = @"SELECT A.CC_RAISE_NO,
                   A.CC_TITLE,
                   TO_CHAR (A.CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE
              FROM CC_RAISE A,
                   (SELECT A.CC_RAISE_NO
                      FROM CC_CHANGE_PLAN_APPROVAL A, CC_RAISE B, CC_REVIEW C
                     WHERE     A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND A.CC_RAISE_NO = C.CC_RAISE_NO
                           AND A.IS_SUBMIT = 'Y'
                           AND A.QUALITY_APPROVAL_STATUS = 'Approved'
                           AND C.COORDINATOR_ID = :param1
                           AND A.CC_RAISE_NO NOT IN (SELECT CC_RAISE_NO
                                                       FROM CC_IMPLEMENTATION)
                    UNION
                    SELECT A.CC_RAISE_NO
                      FROM CC_IMPLEMENTATION A, CC_REVIEW B
                     WHERE     A.IS_SUBMIT = 'N'
                           AND A.CC_RAISE_NO = B.CC_RAISE_NO
                           AND B.COORDINATOR_ID = :param2
                           AND A.CC_RAISE_NO IN (SELECT CC_RAISE_NO
                                                   FROM CC_QUALITY_FINAL_APPROVAL
                                                  WHERE     IS_SUBMIT = 'Y'
                                                        AND REVIEW_STATUS =
                                                               'Review Implementation')) B
             WHERE A.CC_RAISE_NO = B.CC_RAISE_NO";


            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId, userId })));
        }
        public async Task<string> GetPlanApproval(string raiseCCNo)
        {
            var query = @"SELECT  A.CHANGE_PLAN_APPROVAL_ID, 
                        TO_CHAR(A.CHANGE_PLAN_APPROVAL_DATE, 'DD/MM/YYYY') CHANGE_PLAN_APPROVAL_DATE, 
                        A.CC_RAISE_NO, 
                        A.QUALITY_APPROVER_ID, 
                        A.QUALITY_APPROVAL_COMMENT,
                        FN_EMPLOYEE_NAME(A.QUALITY_APPROVER_ID) USER_NAME,
                        QUALITY_APPROVAL_STATUS,
                        IS_SUBMIT
                        FROM
                            CC_CHANGE_PLAN_APPROVAL A
                        WHERE CC_RAISE_NO = :Param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo })));

        }

        public async Task<string> GetImplementationStatusDetails(string raiseCCNo)
        {
            var query = @"SELECT B.IMPLEMENTATION_ID,
                   A.ACTION,
                   A.RESPONSIBILITY,
                   FN_EMPLOYEE_NAME (A.RESPONSIBILITY) RESPONSIBLE,
                   TO_CHAR (A.TARGET_DATE, 'DD/MM/YYYY') AS TARGET_DATE,
                   B.STATUS,
                   B.REMARKS,
                   A.CC_RAISE_NO
              FROM CC_CHANGE_PLAN_ACTION_SUMMARY A, CC_IMPLEMENTATION_PLAN_STATUS B
                  where A.CC_RAISE_NO = B.CC_RAISE_NO(+)
                  and A.RESPONSIBILITY = B.RESPONSIBILITY(+)
                  and A.ACTION = B.ACTION(+)
             and A.CC_RAISE_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo })));
        }
        public async Task<string> FilterImplementationList(ReportParams model)
        {
            var query = @"SELECT C.IMPLEMENTATION_ID,
                        A.CC_RAISE_NO,
                        A.CC_TITLE,
                        A.MANUFACTURING_SITE,
                        A.LOCATION_OF_CHANGE,
                        PRODUCT,
                        A.TYPE_OF_CHANGE,
                        TO_CHAR(C.IMPLEMENTATION_DATE, 'DD/MM/YYYY') IMPLEMENTATION_DATE_VW,
                        A.NATURE_OF_CHANGE,
                        A.DESCRIPTION_OF_THE_CHANGE,
                        A.JUSTIFICATION_OF_CHANGS,
                        A.MILESTONE,
                        C.QUALITY_FINAL_APPROVER_ID,
                        C.IS_SUBMIT
                    FROM 
                        CC_RAISE A,
                        CC_IMPLEMENTATION C
                    WHERE 
                    A.CC_RAISE_NO =C.CC_RAISE_NO
                    AND C.IMPLEMENTED_BY_ID = " + model.USER_ID;

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (C.IMPLEMENTATION_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (C.IMPLEMENTATION_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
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
        public async Task Add(CC_IMPLEMENTATION model)
        {
            model.IMPLEMENTATION_ID = GetLastId("CC_IMPLEMENTATION", "IMPLEMENTATION_ID") + 1;
            model.IMPLEMENTATION_DATE = DateTime.Now;
            if (model.CC_ATTACHMENTs?.Count > 0)
            {
                _unitOfWork.Repository<CC_ATTACHMENT>().AddRange(model.CC_ATTACHMENTs);
            }
            var IdImplementationStatus = GetLastId("CC_IMPLEMENTATION_PLAN_STATUS", "ID");

            //_unitOfWork.Repository<CC_CHANGE_PLAN_FUNC_APPROVER>().AddRange(model.CC_CHANGE_PLAN_FUNC_APPROVERs.ToList());

            foreach (var ImplementationStatus in model.CC_IMPLEMENTATION_PLAN_STATUSes)
            {
                ImplementationStatus.ID = ++IdImplementationStatus;
                ImplementationStatus.ENTRY_DATE = DateTime.Now;
                ImplementationStatus.CC_RAISE_NO = model.CC_RAISE_NO;
                ImplementationStatus.IMPLEMENTATION_ID = model.IMPLEMENTATION_ID;
                ImplementationStatus.ENTERED_BY = model.ENTERED_BY;
                ImplementationStatus.ENTERED_DATE = DateTime.Now;
                ImplementationStatus.ENTERED_TERMINAL = model.ENTERED_TERMINAL;
            }

            _unitOfWork.Repository<CC_IMPLEMENTATION_PLAN_STATUS>().AddRange(model.CC_IMPLEMENTATION_PLAN_STATUSes.ToList());

            _unitOfWork.Repository<CC_IMPLEMENTATION>()
               .Add(model);

            await _unitOfWork.SaveChangesAsync();
        }
        public async Task Update(CC_IMPLEMENTATION model)
        {
            CC_IMPLEMENTATION oldImplementation = (await _commonService.GetDataTableAsyn(@"SELECT * FROM CC_IMPLEMENTATION WHERE IMPLEMENTATION_ID = :param1", _commonService.AddParameter(new string[] { model.IMPLEMENTATION_ID.ToString() })))
               .ToList<CC_IMPLEMENTATION>()
               .FirstOrDefault() ?? throw new Exception("Not Found!");

            model.ENTERED_BY = oldImplementation.ENTERED_BY;
            model.ENTERED_DATE = oldImplementation.ENTERED_DATE;
            model.ENTERED_TERMINAL = oldImplementation.ENTERED_TERMINAL;

            //model.IMPLEMENTATION_ID = GetLastId("CC_IMPLEMENTATION", "IMPLEMENTATION_ID") + 1;

            if (model.CC_ATTACHMENTs?.Count > 0)
            {
                _unitOfWork.Repository<CC_ATTACHMENT>().AddRange(model.CC_ATTACHMENTs);
            }

            var implementationStatusRepo = _unitOfWork.Repository<CC_IMPLEMENTATION_PLAN_STATUS>();

            var olds = await implementationStatusRepo.Get(e => e.CC_RAISE_NO == model.CC_RAISE_NO
                && e.IMPLEMENTATION_ID == model.IMPLEMENTATION_ID).ToListAsync();
            implementationStatusRepo.RemoveRange(olds);

            var implementationStatuslId = GetLastId("CC_IMPLEMENTATION_PLAN_STATUS", "ID");
            foreach (var item in model.CC_IMPLEMENTATION_PLAN_STATUSes)
            {
                item.ENTRY_DATE = DateTime.Now;
                item.IMPLEMENTATION_ID = model.IMPLEMENTATION_ID;
                item.ID = ++implementationStatuslId;
                item.CC_RAISE_NO = model.CC_RAISE_NO;
                item.ENTERED_BY = model.ENTERED_BY;
                item.ENTERED_DATE = model.ENTERED_DATE;
                item.ENTERED_TERMINAL = model.ENTERED_TERMINAL;
                item.UPDATED_BY = model.UPDATED_BY;
                item.UPDATED_DATE = model.UPDATED_DATE;
            }
            //model.IMPLEMENTED_BY_ID =oldImplementation.IMPLEMENTED_BY_ID;
            implementationStatusRepo.AddRange(model.CC_IMPLEMENTATION_PLAN_STATUSes.ToList());

            if (model.IS_SUBMIT == "Y")
            {
                var approval = await _unitOfWork.Repository<CC_QUALITY_FINAL_APPROVAL>().Get()
                    .Where(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();
                if (approval != null)
                {
                    approval.IS_SUBMIT = "N";
                    _unitOfWork.Repository<CC_QUALITY_FINAL_APPROVAL>().Edit(approval);
                }

                await SendMailAndNotificationToQuality(model);
            }


            _unitOfWork.Repository<CC_IMPLEMENTATION>().Edit(model);

            await _unitOfWork.SaveChangesAsync();
        }


        private async Task SendMailAndNotificationToQuality(CC_IMPLEMENTATION model)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            var user = await _userService.FindAsync((int)model.QUALITY_FINAL_APPROVER_ID);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());


            var sub = "Need quality approval for a implementation of CC Record No: " + model.CC_RAISE_NO;
            email.Subject = sub;
            email.Body = MailContent.CC_ImplementationApprovalBody(model.CC_RAISE_NO);
            await _emailService.SendEmailAsync(email);


            noti.NOTIFICATION_TITLE = sub;
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/QualityReview/Index";
            noti.USER_ID = Convert.ToInt32(model.IMPLEMENTED_BY_ID);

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
