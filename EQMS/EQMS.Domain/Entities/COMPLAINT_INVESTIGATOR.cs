using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class COMPLAINT_INVESTIGATOR
    {
        public int ID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }
        public string? COMPLAINT_NO { get; set; }
        public int? USER_ID { get; set; }
        public string? INVESTIGATOR_TYPE { get; set; }
        public string? ACTIVE { get; set; }

        public virtual CUSTOMER_COMPLAINT? COMPLAINT_NONavigation { get; set; }
        public virtual USER_INFO? USER { get; set; }
    }
}
