using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CUSTOMER_COMPLAINT_CC_BACK
    {
        public int ID { get; set; }
        public string COMPLAINT_NO { get; set; } = null!;
        public int CC_ID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }

        public virtual USER_INFO CC { get; set; } = null!;
        public virtual CUSTOMER_COMPLAINT COMPLAINT_NONavigation { get; set; } = null!;
    }
}
