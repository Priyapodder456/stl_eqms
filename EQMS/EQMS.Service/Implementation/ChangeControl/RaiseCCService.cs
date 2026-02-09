using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Repository.Interface;
using EQMS.Repository.UnitOfWork;
using EQMS.Service.Implementation.Security;
using EQMS.Service.Interface;
using EQMS.Service.Interface.ChangeControl;
using EQMS.Service.Interface.Security;
using EQMS.Utility;
using EQMS.Utility.Static;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Service.Implementation.ChangeControl
{
    public class RaiseCCService : BaseService<CC_RAISE>, IRaiseCCService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseService<USER_INFO> _userService;

        public RaiseCCService(IUnitOfWork unitOfWork, ICommonServices commonService,
            IEmailService emailService, IBaseService<USER_INFO> userService,
            INotificationService notificationService, ILogError logger) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<string> TypeOfChangeList()
        {
            var query = @"SELECT ID, NAME FROM TYPE_OF_CHANGE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { })));
        }

        public async Task<string> LocationOfChangeList()
        {
            var query = @"SELECT ID, NAME FROM LOCATION_OF_CHANGE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { })));
        }

        public async Task<string> GetNatureOfChange()
        {
            var query = @"SELECT ID, NAME FROM NATURE_OF_CHANGE";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query,
                _commonService.AddParameter(new string[] { })));
        }

        public Task<string> GetCCRaiseNo()
        {
            return Task.FromResult(_commonService.GetMaximumNumber<string>("SELECT FN_GENERATE_CC_RAISE_NO FROM DUAL"));
        }


        public async Task<string> GetRaiseCC(string raiseCCNo)
        {
            var query = @"SELECT 
                           CC_RAISE_NO,
                           CC_RAISE_ID,
                           TO_CHAR(CC_RAISE_DATE, 'DD/MM/YYYY') CC_RAISE_DATE_VW,
                           CC_TITLE,
                           A.MANUFACTURING_SITE,
                           B.MANUFACTURING_SITE_NAME,
                           LOCATION_OF_CHANGE,
                           PRODUCT,
                           TYPE_OF_CHANGE,
                           NATURE_OF_CHANGE,
                           DESCRIPTION_OF_THE_CHANGE,
                           JUSTIFICATION_OF_CHANGS,
                           MILESTONE,
                           FN_EMPLOYEE_NAME(REVIEWER_ID) REVIEWER_NAME,
                           FN_EMPLOYEE_NAME(RISER_ID) RISER_NAME,
                           IS_SUBMIT
                    FROM CC_RAISE A, MANUFACTURING_SITE_INFO B
                    WHERE A.MANUFACTURING_SITE = B.MANUFACTURING_SITE_CODE
                    AND CC_RAISE_NO = :param1 ";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { raiseCCNo })));
        }

        public async Task Add(CC_RAISE model)
        {
            // Set the CC_RAISE_DATE to the current date and time.
            model.CC_RAISE_DATE = DateTime.Now;

            // Get the CC_RAISE_NO asynchronously.
            string ccRaiseNo = await GetCCRaiseNo();
            model.CC_RAISE_NO = ccRaiseNo;

            await InsertAsync(model);

            if (model.IS_SUBMIT == "Y")
            {
                // Send mail and notification to the recipients asynchronously.
                await SendMailAndNotification(model);
            }
        }

        public async Task Update(CC_RAISE model)
        {
            //List<QueryPattern> listOfQuery = new List<QueryPattern>();

            var query = @"SELECT * FROM CC_RAISE WHERE CC_RAISE_NO = :param1";
            var oldCCRaise = (await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { model.CC_RAISE_NO }))).ToList<CC_RAISE>().FirstOrDefault();
            oldCCRaise.CC_TITLE = model.CC_TITLE;
            oldCCRaise.MANUFACTURING_SITE = model.MANUFACTURING_SITE;
            oldCCRaise.LOCATION_OF_CHANGE = model.LOCATION_OF_CHANGE;
            oldCCRaise.PRODUCT = model.PRODUCT;
            oldCCRaise.TYPE_OF_CHANGE = model.TYPE_OF_CHANGE;
            oldCCRaise.NATURE_OF_CHANGE = model.NATURE_OF_CHANGE;
            oldCCRaise.DESCRIPTION_OF_THE_CHANGE = model.DESCRIPTION_OF_THE_CHANGE;
            oldCCRaise.JUSTIFICATION_OF_CHANGS = model.JUSTIFICATION_OF_CHANGS;
            oldCCRaise.MILESTONE = model.MILESTONE;
            oldCCRaise.REVIEWER = model.REVIEWER;
            oldCCRaise.UPDATED_DATE = DateTime.Now;
            oldCCRaise.UPDATED_BY = model.UPDATED_BY;
            oldCCRaise.IS_SUBMIT = model.IS_SUBMIT;
            oldCCRaise.REVIEWER_ID = model.REVIEWER_ID;

            if (model.CC_ATTACHMENTs.Count > 0)
            {
                _unitOfWork.Repository<CC_ATTACHMENT>().AddRange(model.CC_ATTACHMENTs.ToList());
            }

            //if it's a old one and came for more information.
            //then make the issubmit negetive for to review it again
            if(model.IS_SUBMIT == "Y")
            {
                var review = await _unitOfWork.Repository<CC_REVIEW>().Get()
                    .Where(e => e.CC_RAISE_NO == model.CC_RAISE_NO)
                    .FirstOrDefaultAsync();

                if(review != null)
                {
                    review.IS_SUBMIT = "N";
                }
            }

            _unitOfWork.Repository<CC_RAISE>().Edit(oldCCRaise);
            await _unitOfWork.SaveChangesAsync();

            if (model.IS_SUBMIT == "Y")
            {
                await SendMailAndNotification(model);
            }
        }

        public async Task DeleteAttachment(int id)
        {
            _unitOfWork.Repository<CC_ATTACHMENT>()
                .Remove(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<string> GetCCRaises(ReportParams model)
        {
            var query = @"SELECT CC_RAISE_ID,
                        CC_RAISE_NO,
                        CC_RAISE_DATE,
                        TO_CHAR(CC_RAISE_DATE, 'DD/MM/YYYY')CC_RAISE_DATE_VW,
                        CC_TITLE,
                        MANUFACTURING_SITE,
                        LOCATION_OF_CHANGE,
                        PRODUCT,
                        TYPE_OF_CHANGE,
                        NATURE_OF_CHANGE,
                        DESCRIPTION_OF_THE_CHANGE,
                        JUSTIFICATION_OF_CHANGS,
                        MILESTONE,
                        REVIEWER_ID,
                        RISER_ID,
                        IS_SUBMIT
                    FROM CC_RAISE A
                    WHERE  RISER_ID = " + model.USER_ID;

            if (model.DATE_FROM != null)
            {
                query += " AND TRUNC (A.CC_RAISE_DATE) >= TO_DATE ('" + model.DATE_FROM.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            if (model.DATE_TO != null)
            {
                query += " AND TRUNC (A.CC_RAISE_DATE) <= TO_DATE ('" + model.DATE_TO.Value.ToString("dd/MM/yyyy") + "', 'DD/MM/YYYY')";
            }

            //if (model.BRAND_ID != null && model.BRAND_ID != 0)
            //{
            //    query += " AND B.BRAND_ID = '" + model.BRAND_ID + "'";
            //}

            //if (!string.IsNullOrWhiteSpace(model.PRODUCT))
            //{
            //    query += " AND A.PRODUCT LIKE '%" + model.PRODUCT + "%'";
            //}

            if (!string.IsNullOrWhiteSpace(model.NATURE_OF_CHANGE))
            {
                query += " AND A.NATURE_OF_CHANGE = '" + model.NATURE_OF_CHANGE + "'";
            }

            if (!string.IsNullOrWhiteSpace(model.SUBMIT_STATUS))
            {
                query += " AND A.IS_SUBMIT = '" + model.SUBMIT_STATUS + "'";
            }

            query += " ORDER BY CC_RAISE_NO";
            return _commonService.DataTableToJSON(
                await _commonService.GetDataTableAsyn(query));
        }


        public async Task SendMailAndNotification(CC_RAISE model)
        {
            // send email to HoQ members
            EmailConfiguration email = new EmailConfiguration();
            NOTIFICATION noti = new NOTIFICATION();
            var user = await _userService.FindAsync((int)model.REVIEWER_ID);
            email.ToEmail = user.EMAIL;
            noti.Viewers.Add(user?.USER_ID.ToString());


            var sub = "Change Control Raise: " + model.CC_RAISE_NO + " - " + model.CC_TITLE;
            email.Subject = sub;
            email.Body = MailContent.CC_RaiseBody(model.CC_TITLE);
            await _emailService.SendEmailAsync(email);


            noti.NOTIFICATION_TITLE = "New Complaint Raise";
            noti.NOTIFICATION_BODY = sub;
            noti.LINK = "/ChangeControl/ChangeReview/Index";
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