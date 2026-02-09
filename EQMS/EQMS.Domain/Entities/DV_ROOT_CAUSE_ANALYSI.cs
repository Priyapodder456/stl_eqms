using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_ROOT_CAUSE_ANALYSI
    {
        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public string? ANALYSIS { get; set; }
        public string ASSESS_BY { get; set; } = null!;
        public DateTime ASSESS_DATE { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public DateTime ENTRY_DATE { get; set; }

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
    }
}
