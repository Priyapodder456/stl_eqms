using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_IMPLEMENTATION
    {
        public CC_IMPLEMENTATION()
        {
            CC_IMPLEMENTATION_PLAN_STATUSes = new HashSet<CC_IMPLEMENTATION_PLAN_STATUS>();
        }

        public int IMPLEMENTATION_ID { get; set; }
        public DateTime IMPLEMENTATION_DATE { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public int QUALITY_FINAL_APPROVER_ID { get; set; }
        public int IMPLEMENTED_BY_ID { get; set; }
        public string? IS_SUBMIT { get; set; }
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }

        public virtual CC_CHANGE_PLAN_APPROVAL CC_RAISE_NONavigation { get; set; } = null!;
        public virtual USER_INFO IMPLEMENTED_BY { get; set; } = null!;
        public virtual USER_INFO QUALITY_FINAL_APPROVER { get; set; } = null!;
        public virtual ICollection<CC_IMPLEMENTATION_PLAN_STATUS> CC_IMPLEMENTATION_PLAN_STATUSes { get; set; }
    }
}
