using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class NATURE_OF_COMPLAINT_INFO
    {
        public NATURE_OF_COMPLAINT_INFO()
        {
            CUSTOMER_COMPLAINTs = new HashSet<CUSTOMER_COMPLAINT>();
        }

        public int NATURE_OF_COMPLAINT_ID { get; set; }
        public string NATURE_OF_COMPLAINT_CODE { get; set; } = null!;
        public string NATURE_OF_COMPLAINT_NAME { get; set; } = null!;
        public string? STATUS { get; set; }
        public string? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }

        public virtual ICollection<CUSTOMER_COMPLAINT> CUSTOMER_COMPLAINTs { get; set; }
    }
}
