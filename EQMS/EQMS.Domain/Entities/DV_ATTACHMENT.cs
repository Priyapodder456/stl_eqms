using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_ATTACHMENT
    {
        public int ATTACHMENT_ID { get; set; }
        public DateTime? ATTACHMENT_DATE { get; set; }
        public string? ATTACHMENT_NAME { get; set; }
        public string? ATTACHMENT_FROM { get; set; }
        public string? ATTACHMENT_LINK { get; set; }
        public byte[]? ATTACHMENT_FILE { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public int? USER_ID { get; set; }
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
    }
}
