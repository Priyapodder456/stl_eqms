using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class FUNCTIONAL_APPROVAL
    {
        public int ID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }
        public string COMPLAINT_NO { get; set; } = null!;
        public string? COMMENTS { get; set; }
        public string? STATUS { get; set; }
        public int REVIEWED_BY { get; set; }
        public string? IS_SUBMIT { get; set; }

        public virtual CUSTOMER_COMPLAINT COMPLAINT_NONavigation { get; set; } = null!;
    }
}
