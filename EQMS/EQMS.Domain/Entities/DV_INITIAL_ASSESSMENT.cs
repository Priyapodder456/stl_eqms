using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_INITIAL_ASSESSMENT
    {
        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public string? IMPACT_ASSESSMENT { get; set; }
        public string? RECOMMENDATION { get; set; }
        public int ASSESS_BY { get; set; }
        public DateTime ASSESS_DATE { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public DateTime ENTRY_DATE { get; set; }
        public string? CATEGORIZATION { get; set; }
        public string? REPEAT_OCCURRENCE { get; set; }
        public string? PREVIOUS_DEVIATION_NO { get; set; }

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
    }
}
