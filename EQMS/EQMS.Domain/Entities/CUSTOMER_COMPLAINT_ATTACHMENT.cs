using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CUSTOMER_COMPLAINT_ATTACHMENT
    {
        public int ATTACHMENT_ID { get; set; }
        public DateTime? ATTACHMENT_DATE { get; set; }
        public string? COMPLAINT_NO { get; set; }
        public string? ATTACHMENT_FROM { get; set; }
        public string? ATTACHMENT_LINK { get; set; }
        public byte[]? ATTACHMENT_FILE { get; set; }
        public int? USER_ID { get; set; }
        public string? STATUS { get; set; }
        public string? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? ATTACHMENT_NAME { get; set; }
        public int? INVESTIGATION_ID { get; set; }

        public virtual CUSTOMER_COMPLAINT? COMPLAINT_NONavigation { get; set; }
        public virtual COMPLAINT_INVESTIGATION? INVESTIGATION { get; set; }
    }
}
