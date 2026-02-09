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
    public class ComplaintService : BaseService<CUSTOMER_COMPLAINT>, IComplaintService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;
        private readonly IBaseService<EMAIL_GROUP_DTL> _emailGroupDtlService;


        public ComplaintService(IUnitOfWork unitOfWork, ICommonServices commonService,
            IEmailService emailService, IBaseService<USER_INFO> userService, IBaseService<EMAIL_GROUP_DTL> emailGroupDtlService,
            INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _emailGroupDtlService = emailGroupDtlService;
            _logger = logger;
        }

        public Task<string> GetComplaintNo()
        {
            return Task.FromResult(_commonService.GetMaximumNumber<string>("SELECT FN_GENERATE_COMPLAINT_NO FROM DUAL"));
        }

        public async Task<string> Get(string complaintNo)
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
                   A.IS_CANCELED,
                   C.NATURE_OF_COMPLAINT_NAME NATURE_OF_COMPLAINT,
                   D.MANUFACTURING_SITE_NAME MANUFACTURING_SITE,
                   FN_EMPLOYEE_NAME (A.RAISE_BY) RAISE_BY,
                   FN_EMPLOYEE_NAME(A.SEND_TO) ASSIGNED_TO,
                   CASE
                      WHEN A.IS_CANCELED = 'Y' THEN 'Canceled'
                      WHEN A.IS_SUBMIT = 'Y' THEN 'Submitted'
                      ELSE 'Draft'
                   END
                      COMPLAINT_STATUS
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   MANUFACTURING_SITE_INFO D
             WHERE     A.PRODUCT_CODE = B.SKU_CODE(+)
                   AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                   AND A.COMPLAINT_NO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { complaintNo })));
        }

        public async Task<string> GetComplaintList(string userId)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                   TO_CHAR (A.COMPLAINT_DATE, 'DD/MM/YYYY') COMPLAINT_DATE,
                   A.TITLE_OF_COMPLAINT,
                   TO_CHAR (A.COMPLAINT_RECEIVE_DATE, 'DD/MM/YYYY') COMPLAINT_RECEIVE_DATE,
                   PRODUCT_CODE,
                   B.SKU_NAME PRODUCT_NAME,
                   B.PACK_SIZE,
                   A.BATCH_NO,
                   A.COMPLAINT_RECEIVE_FROM,
                   A.COMPLAINT_DETAILS,
                   A.IS_CANCELED,
                   C.NATURE_OF_COMPLAINT_NAME NATURE_OF_COMPLAINT,
                   D.MANUFACTURING_SITE_NAME MANUFACTURING_SITE
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C,
                   MANUFACTURING_SITE_INFO D
              WHERE    A.PRODUCT_CODE = B.SKU_CODE(+)
                   AND A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.MANUFACTURING_SITE_CODE = D.MANUFACTURING_SITE_CODE(+)
                   AND A.IS_SUBMIT = 'Y'
                   AND A.SEND_TO = :param1";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { userId })));
        }

        public async Task Add(CUSTOMER_COMPLAINT model)
        {
            model.COMPLAINT_DATE = DateTime.Now;
            model.COMPLAINT_NO = await GetComplaintNo();

            // Handle CC Groups
            if (!string.IsNullOrEmpty(model.GROUP_ID))
            {
                var ccId = GetLastId("CC_GROUP", "ID");
                var groupIds = model.GROUP_ID.Split(",")
                    .Where(id => !string.IsNullOrEmpty(id))
                    .Select(id => id.Trim());

                foreach (var groupIdStr in groupIds)
                {
                    if (int.TryParse(groupIdStr, out int groupId))
                    {
                        var cc = new CC_GROUP
                        {
                            ID = ++ccId,
                            COMPLAINT_NO = model.COMPLAINT_NO,
                            GROUP_ID = groupId
                        };
                        model.CC_GROUPs.Add(cc);
                    }
                }
            }

            await InsertAsync(model);

            // Handle notification
            var userIds = model.SEND_CC?.Split(",");
            if (model.IS_SUBMIT == "Y" && userIds != null)
            {
                await SendMailAndNotification(model, userIds);
            }
        }
              
        public async Task Update(CUSTOMER_COMPLAINT complaint)
        {
            // Get existing complaint details
            var query = @"SELECT * FROM CUSTOMER_COMPLAINT WHERE COMPLAINT_NO = :param1";
            var oldComplaint = (await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { complaint.COMPLAINT_NO })))
                .ToList<CUSTOMER_COMPLAINT>()
                .FirstOrDefault();

            complaint.COMPLAINT_DATE = oldComplaint.COMPLAINT_DATE;
            complaint.RAISE_BY = oldComplaint.RAISE_BY;

            // Handle CC Groups
            if (!string.IsNullOrEmpty(complaint.GROUP_ID))
            {
                var ccGroupRepo = _unitOfWork.Repository<CC_GROUP>();
                var groupIds = complaint.GROUP_ID.Split(",")
                    .Where(id => !string.IsNullOrEmpty(id))
                    .Select(id => id.Trim());

                // Get existing CC groups for this complaint
                var existingGroups = await ccGroupRepo.Get()
                    .Where(e => e.COMPLAINT_NO == complaint.COMPLAINT_NO)
                    .ToListAsync();

                // Add new groups
                var ccId = GetLastId("CC_GROUP", "ID");
                foreach (var groupIdStr in groupIds)
                {
                    if (int.TryParse(groupIdStr, out int groupId))
                    {
                        if (!existingGroups.Any(e => e.GROUP_ID == groupId))
                        {
                            var cc = new CC_GROUP
                            {
                                ID = ++ccId,
                                COMPLAINT_NO = complaint.COMPLAINT_NO,
                                GROUP_ID = groupId
                            };
                            ccGroupRepo.Add(cc);
                        }
                    }
                }

                // Remove groups that are no longer selected
                var groupIdsToKeep = groupIds.Select(id => Convert.ToInt32(id)).ToList();
                var groupsToRemove = existingGroups
                    .Where(g => !groupIdsToKeep.Contains(g.GROUP_ID))
                    .ToList();

                if (groupsToRemove.Any())
                {
                    ccGroupRepo.RemoveRange(groupsToRemove);
                }
            }
            else
            {
                // If no groups provided, remove all existing groups
                var ccGroupRepo = _unitOfWork.Repository<CC_GROUP>();
                var existingGroups = await ccGroupRepo.Get()
                    .Where(e => e.COMPLAINT_NO == complaint.COMPLAINT_NO)
                    .ToListAsync();

                if (existingGroups.Any())
                {
                    ccGroupRepo.RemoveRange(existingGroups);
                }
            }

            // Handle attachments
            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>()
                .AddRange(complaint.CUSTOMER_COMPLAINT_ATTACHMENTs.ToList());

            // Update customer complaint
            _unitOfWork.Repository<CUSTOMER_COMPLAINT>().Edit(complaint);

            await _unitOfWork.SaveChangesAsync();

            // Handle notifications if complaint is submitted
            var userIds = complaint.SEND_CC?.Split(",");
            if (complaint.IS_SUBMIT == "Y" && userIds != null)
            {
                await SendMailAndNotification(complaint, userIds);
            }
        }
             
        public async Task SendMailAndNotification(CUSTOMER_COMPLAINT model, string[] userIds)
        {
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();

            // Get SEND_TO user details
            var sendToUser = await _userService.FindAsync((int)model.SEND_TO);
            var sendToEmail = sendToUser?.EMAIL?.Trim().ToLower();

            // Initialize collections for tracking unique emails and user IDs
            HashSet<string> uniqueEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> uniqueUserIds = new HashSet<string>();

            // Add SEND_TO user if valid
            if (!string.IsNullOrEmpty(sendToEmail))
            {
                email.ToEmail = sendToEmail;
                uniqueEmails.Add(sendToEmail);
                if (sendToUser != null)
                {
                    uniqueUserIds.Add(sendToUser.USER_ID.ToString());
                }
            }

            // Process CC recipients
            if (userIds != null && userIds.Length > 0 && !string.IsNullOrEmpty(model.GROUP_ID))
            {
                var groupIds = model.GROUP_ID.Split(',')
                    .Where(id => !string.IsNullOrEmpty(id))
                    .Select(id => int.Parse(id))
                    .ToList();

                var ccEmails = new List<string>();

                foreach (var userId in userIds)
                {
                    try
                    {
                        int userIdInt = Convert.ToInt32(userId);
                        var emailDetails = await _emailGroupDtlService.GetAsync(
                            e => e.USER_ID == userIdInt && groupIds.Contains(e.MST_ID)
                        );

                        foreach (var emailDetail in emailDetails)
                        {
                            if (emailDetail != null && !string.IsNullOrEmpty(emailDetail.EMAIL))
                            {
                                string userEmail = emailDetail.EMAIL.Trim().ToLower();

                                // Only add if email is not already included and different from SEND_TO
                                if (uniqueEmails.Add(userEmail))  // Returns true if email was added (wasn't present)
                                {
                                    ccEmails.Add(emailDetail.EMAIL);
                                    uniqueUserIds.Add(userId);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(ex);
                        continue;
                    }
                }

                // Set CC emails (joined with semicolon)
                email.CC = string.Join(";", ccEmails);
            }

            // Set notification viewers
            noti.Viewers = uniqueUserIds.ToList();

            // Set email content
            email.Subject = $"Complaint Raise: {model.COMPLAINT_NO} - {model.TITLE_OF_COMPLAINT}";
            email.Body = MailContent.COMPLAINT_RAISE_BODY;

            // Send email
            await _emailService.SendEmailAsync(email);

            // Set up notification
            noti.NOTIFICATION_POLICY_ID = 1;
            noti.NOTIFICATION_TITLE = "New Complaint Raise";
            noti.NOTIFICATION_BODY = $"Complaint Raise: {model.COMPLAINT_NO} - {model.TITLE_OF_COMPLAINT}";
            noti.LINK = "/QMS/InitialAssessment/ComplaintAssement";
            noti.NOTIFICATION_DATE = DateTime.Now;
            noti.COMPANY_ID = 1;
            noti.UNIT_ID = 1;
            noti.USER_ID = Convert.ToInt32(model.RAISE_BY);
            noti.STATUS = Status.Active;

            // Send notification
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

        public async Task DeleteAttachment(int id)
        {
            _unitOfWork.Repository<CUSTOMER_COMPLAINT_ATTACHMENT>()
                .Remove(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<string> GetInvestigators()
        {
            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(@"SELECT U.USER_ID, U.EMAIL, U.USER_NAME,U.EMPLOYEE_NAME, U.EMPLOYEE_ID  FROM USER_INFO U WHERE U.USER_TYPE_ID=4", _commonService.AddParameter(new string[] { })));
        }

        public async Task<string> GetComplaints(ReportParams model)
        {
            var query = @"SELECT A.COMPLAINT_NO,
                   A.COMPLAINT_DATE,
                   A.TITLE_OF_COMPLAINT,
                   C.NATURE_OF_COMPLAINT_NAME,
                   B.SKU_NAME PRODUCT_NAME,
                   A.COMPLAINT_RECEIVE_FROM,
                   A.IS_CANCELED,
                   A.IS_SUBMIT,
                   COMPLAINT_RECEIVE_DATE,
                   PRODUCT_CODE,
                   BATCH_NO,
                   A.NATURE_OF_COMPLAINT_CODE,
                   MANUFACTURING_SITE_CODE,
                   COMPLAINT_DETAILS,
                   RAISE_BY,
                   REVIEW_STATUS,
                   SEND_TO
              FROM CUSTOMER_COMPLAINT A,
                   PRODUCT_INFO B,
                   NATURE_OF_COMPLAINT_INFO C
             WHERE     A.NATURE_OF_COMPLAINT_CODE = C.NATURE_OF_COMPLAINT_CODE(+)
                   AND A.PRODUCT_CODE = B.SKU_CODE(+)
                   AND RAISE_BY=" + model.USER_ID;

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (A.COMPLAINT_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (A.COMPLAINT_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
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
                query += " AND A.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY COMPLAINT_NO";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetGroupMail()
        {
            var query = @"SELECT 
                                A.MST_ID,
                                A.NAME,
                                LISTAGG(B.USER_ID, ', ') WITHIN GROUP (ORDER BY B.USER_ID) AS USER_ID,
                                LISTAGG(B.EMAIL, ', ') WITHIN GROUP (ORDER BY B.EMAIL) AS EMAIL
                            FROM 
                                EMAIL_GROUP_MST A
                            JOIN 
                                EMAIL_GROUP_DTL B ON A.MST_ID = B.MST_ID
                            GROUP BY 
                                A.MST_ID, A.NAME ";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { })));
        }
    }
}