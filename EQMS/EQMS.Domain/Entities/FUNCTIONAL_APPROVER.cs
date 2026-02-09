using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class FUNCTIONAL_APPROVER
    {
        public int ID { get; set; }
        public int USER_ID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }
        public string? REVIEWER_TYPE { get; set; }
        public string COMPLAINT_NO { get; set; } = null!;
        public int? INVESTIGATION_ID { get; set; }
        public int? REVIEWER_SLNO { get; set; }

        public virtual CUSTOMER_COMPLAINT COMPLAINT_NONavigation { get; set; } = null!;
        public virtual COMPLAINT_INVESTIGATION? INVESTIGATION { get; set; }
        public virtual USER_INFO USER { get; set; } = null!;
    }
}
