using EQMS.Domain.Common;
using EQMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Service.Interface.Security
{
    public interface IEmailAndNotificationService : IBaseService<EMAIL_GROUP_MST>
    {
        Task<string> GetReviewData(string mstId);
        Task<string> GetAllUser();
       Task Add(EMAIL_GROUP_MST model);
       Task Update(EMAIL_GROUP_MST model);
       Task<string> GetFilteredReview(ReportParams model);
    }
}
