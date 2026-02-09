using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_ATTACHMENT
    {
        public int ATTACHMENT_ID { get; set; }
        public DateTime? ATTACHMENT_DATE { get; set; }
        public string? ATTACHMENT_NAME { get; set; }
        public string? ATTACHMENT_FROM { get; set; }
        public string? ATTACHMENT_LINK { get; set; }
        public byte[]? ATTACHMENT_FILE { get; set; }
        public string? CC_RAISE_NO { get; set; }
        public int? USER_ID { get; set; }
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }

        public virtual CC_RAISE? CC_RAISE_NONavigation { get; set; }
        public virtual USER_INFO? USER { get; set; }
    }
}
