using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using EQMS.Domain.ViewModels.Deviation;
using EQMS.Repository.UnitOfWork;
using EQMS.Repository;
using EQMS.Service.Interface.Deviation;
using EQMS.Service.Interface.Security;
using EQMS.Service.Interface;
using EQMS.Utility.Static;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EQMS.Repository.Interface;
using EQMS.Utility;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Service.Implementation.Security
{
    public class EmailAndNotificationService : BaseService<EMAIL_GROUP_MST>, IEmailAndNotificationService
    {
        private readonly ICommonServices _commonService;
        private readonly IEmailService _emailService;
        private readonly INotificationService _notificationService;
        private readonly ILogError _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<EMAIL_GROUP_MST> _repository;
        private readonly INotificationConfigurationService _notificationConfigureService;
        private readonly IBaseService<USER_INFO> _userService;

        public EmailAndNotificationService(IUnitOfWork unitOfWork,
            ICommonServices commonService,
            IEmailService emailService,
            INotificationService notificationService,
            ILogError logger,
            IBaseService<USER_INFO> userService,
            INotificationConfigurationService notificationConfigureService) : base(unitOfWork, commonService)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _emailService = emailService;
            _notificationService = notificationService;
            _logger = logger;
            _userService = userService;
            _repository = _unitOfWork.Repository<EMAIL_GROUP_MST>();
            _notificationConfigureService = notificationConfigureService;
        }      

        public async Task<string> GetReviewData(string mstId)
        {
            var query = @"SELECT A.MST_ID,
                                   A.NAME,
                                   B.DTL_ID,
                                   B.USER_ID,
                                   B.EMAIL,
                                   C.EMPLOYEE_NAME,
                                   C.DESIGNATION,
                                   C.DEPARTMENT
                            FROM EMAIL_GROUP_MST A
                            JOIN EMAIL_GROUP_DTL B ON A.MST_ID = B.MST_ID
                            LEFT JOIN USER_INFO C ON B.USER_ID = C.USER_ID
                                                        where A.MST_ID= :param1 ";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] { mstId})));
        }

        public async Task<string> GetAllUser()
        {
            var query = @"SELECT USER_ID,
                                   EMAIL,
                                   USER_NAME,
                                   DESIGNATION,
                                   EMPLOYEE_ID,
                                   EMPLOYEE_NAME,
                                   DEPARTMENT
                              FROM USER_INFO ";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query, _commonService.AddParameter(new string[] {  })));
        }

        public async Task Add(EMAIL_GROUP_MST model)
        {
            // Get new IDs
            model.MST_ID = _commonService.GetLastId("EMAIL_GROUP_MST", "MST_ID") + 1;
            var detailId = _commonService.GetLastId("EMAIL_GROUP_DTL", "DTL_ID");

            // Set MST_ID for all details and generate DTL_IDs
            foreach (var item in model.EMAIL_GROUP_DTLs)
            {
                item.DTL_ID = ++detailId;
                item.MST_ID = model.MST_ID;
            }

            _repository.Add(model);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(EMAIL_GROUP_MST model)
        {
            if (model.EMAIL_GROUP_DTLs != null)
            {
                // Get existing detail records
                var existingDetails = await _unitOfWork.Repository<EMAIL_GROUP_DTL>()
                    .Get(e => e.MST_ID == model.MST_ID)
                    .AsNoTracking()
                    .ToListAsync();

                // Find records to remove (those in existing but not in new data)
                var detailsToRemove = existingDetails
                    .Where(existing => !model.EMAIL_GROUP_DTLs.Any(newDetail =>
                        newDetail.DTL_ID == existing.DTL_ID))
                    .ToList();

                // Remove records that are no longer present
                if (detailsToRemove.Any())
                {
                    _unitOfWork.Repository<EMAIL_GROUP_DTL>().RemoveRange(detailsToRemove);
                }

                // Get the last ID for new records
                var lastDtlId = GetLastId("EMAIL_GROUP_DTL", "DTL_ID");

                foreach (var item in model.EMAIL_GROUP_DTLs)
                {
                    if (item.DTL_ID == 0) // Only for new records
                    {
                        item.DTL_ID = ++lastDtlId;
                        item.MST_ID = model.MST_ID;
                        _unitOfWork.Repository<EMAIL_GROUP_DTL>().Add(item);
                    }
                    else // For existing records
                    {
                        item.MST_ID = model.MST_ID;
                        _unitOfWork.Repository<EMAIL_GROUP_DTL>().Edit(item);
                    }
                }
            }

            // Save changes to the EMAIL_GROUP_DTL table
            await _unitOfWork.SaveChangesAsync();

            // Update the main EMAIL_GROUP_MST entity
            var oldData = await _unitOfWork.Repository<EMAIL_GROUP_MST>()
                .Get(e => e.MST_ID == model.MST_ID)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (oldData == null)
            {
                throw new Exception("Email Group Master record not found!");
            }

            _unitOfWork.Repository<EMAIL_GROUP_MST>().Edit(model);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<string> GetFilteredReview(ReportParams model)
        {
            // Define the query with a parameter for MST_ID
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
                                A.MST_ID, A.NAME";           

            // Execute the query with the parameter
            var dataTable = await _commonService.GetDataTableAsyn(query);

            // Convert the result to JSON
            return _commonService.DataTableToJSON(dataTable);
        }


    }
}
