using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_QA_EVALUATION
    {
        public string DEVIATION_NO { get; set; } = null!;
        public string EVALUATED_BY { get; set; } = null!;
        public DateTime EVALUATION_DATE { get; set; }
        public DateTime? START_DATE { get; set; }
        public DateTime? END_DATE { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public int ID { get; set; }
        public string? REPEAT_OCCURRENCE { get; set; }
        public string? PREVIOUS_DEVIATION_NO { get; set; }
        public string? CATEGORIZATION { get; set; }
        public string ASSESS_BY { get; set; } = null!;
        public DateTime ASSESS_DATE { get; set; }
        public DateTime ENTRY_DATE { get; set; }

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
    }
}
