using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_REVIEW_IMPACT_ASSESSOR
    {
        public int ID { get; set; }
        public int REVIEW_ID { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public int IMPACT_ASSESSOR_ID { get; set; }
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? UPDATED_TERMINAL { get; set; }

        public virtual CC_RAISE CC_RAISE_NONavigation { get; set; } = null!;
        public virtual USER_INFO IMPACT_ASSESSOR { get; set; } = null!;
        public virtual CC_REVIEW REVIEW { get; set; } = null!;
    }
}
