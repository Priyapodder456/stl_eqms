using EQMS.Domain.Entities;
using EQMS.Repository;
using EQMS.Repository.Interface;
using EQMS.Repository.UnitOfWork;
using EQMS.Service.Interface.Security;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Service.Implementation.Deviation
{
    public class NotificationConfigurationService : BaseService<NOTIFICATION_CONFIGURATION>, INotificationConfigurationService
    {
        private readonly ICommonServices _commonService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<NOTIFICATION_CONFIGURATION> _repository;

        public NotificationConfigurationService(IUnitOfWork unitOfWork, ICommonServices commonService) : base(unitOfWork)
        {
            _commonService = commonService;
            _unitOfWork = unitOfWork;
            _repository = unitOfWork.Repository<NOTIFICATION_CONFIGURATION>();
        }

        public async Task<string> GetConfigurations()
        {
            var query = @"SELECT NVL(B.ID, 0) ID, A.MENU_ID, A.MENU_NAME, B.EMAILS, B.SYSTEM_NOTIFICATIONS
                            FROM MENU_CONFIGURATION A, NOTIFICATION_CONFIGURATION B
                           WHERE A.MENU_ID = B.MENU_ID(+) AND MODULE_ID = 4
                           AND A.STATUS = 'Active'
                        ORDER BY ORDER_BY_SLNO";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetUsers()
        {
            var query = @"SELECT USER_ID, EMAIL, EMPLOYEE_NAME, DESIGNATION, USER_NAME FROM USER_INFO
                WHERE STATUS = 'Active'";

            return _commonService.DataTableToJSON(await _commonService.GetDataTableAsyn(query));
        }

        public async Task<string> GetEmails(int menuId)
        {
            var emails = await _repository.Get()
                .Where(e => e.MENU_ID == menuId)
                .Select(e => e.EMAILS)
                .FirstOrDefaultAsync();

            return emails;
        }

        public async Task<List<string>> GetNotificationUsers(int menuId)
        {
            var users = await _repository.Get()
                .Where(e => e.MENU_ID == menuId)
                .Select(e => e.SYSTEM_NOTIFICATIONS)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(users))
            {
                // Log the message or handle the case when users is null or empty
                return new List<string>();
            }

            return users.Split(",").ToList();
        }

        public async Task AddOrUpdate(List<NOTIFICATION_CONFIGURATION> list)
        {
            var id = _commonService.GetLastId("NOTIFICATION_CONFIGURATION", "MENU_ID");

            foreach (var item in list)
            {
                if (item.ID != 0)
                {
                    var noti = await _repository.Get().Where(e => e.ID == item.ID)
                        .AsNoTracking()
                        .FirstOrDefaultAsync();

                    noti.EMAILS = item.EMAILS;
                    noti.SYSTEM_NOTIFICATIONS = item.SYSTEM_NOTIFICATIONS;

                    _repository.Edit(noti);
                }
                else
                {
                    item.ID = ++id;
                    _repository.Add(item);
                }
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}