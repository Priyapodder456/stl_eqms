using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_IMPLEMENTATION_PLAN_STATUS
    {
        public int ID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }
        public int IMPLEMENTATION_ID { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public string ACTION { get; set; } = null!;
        public string? RESPONSIBILITY { get; set; }
        public string STATUS { get; set; } = null!;
        public string? REMARKS { get; set; }
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }

        public virtual CC_RAISE CC_RAISE_NONavigation { get; set; } = null!;
        public virtual CC_IMPLEMENTATION IMPLEMENTATION { get; set; } = null!;
    }
}
