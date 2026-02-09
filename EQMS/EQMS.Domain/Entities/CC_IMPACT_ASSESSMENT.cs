using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_IMPACT_ASSESSMENT
    {
        public int IMPACT_ASSESSMENT_ID { get; set; }
        public DateTime IMPACT_ASSESSMENT_DATE { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string RISK_ASSESSMENT { get; set; } = null!;
        public string IS_SUBMIT { get; set; } = null!;
        public int ASSESSMENT_BY { get; set; }
        public string? CAME_FROM { get; set; }

        public virtual CC_REVIEW CC_RAISE_NONavigation { get; set; } = null!;
    }
}
