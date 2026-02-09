using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_IMMEDIATE_ACTION
    {
        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public string? IMMEDIATE_ACTION { get; set; }
        public string? BRIEF_DESCRIPTION { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public string ASSESS_BY { get; set; } = null!;
        public DateTime ASSESS_DATE { get; set; }
        public DateTime ENTRY_DATE { get; set; }

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
    }
}
