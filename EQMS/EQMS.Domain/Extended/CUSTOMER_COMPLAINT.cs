using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class CUSTOMER_COMPLAINT
    {
        [NotMapped]
        public string SEND_CC { get; set; }
        [NotMapped]
        public string GROUP_ID { get; set; }
        [NotMapped]
        public string PRODUCT_NAME { get; set; }
        [NotMapped]
        public virtual ICollection<COMPLAINT_REVIEW_ASSESMENT> COMPLAINT_REVIEW_ASSESMENTs { get; set; }
    }
}
