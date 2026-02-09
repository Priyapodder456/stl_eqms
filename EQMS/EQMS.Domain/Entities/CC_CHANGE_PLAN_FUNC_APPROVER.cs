using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_CHANGE_PLAN_FUNC_APPROVER
    {
        public int ID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }
        public int CHANGE_PLAN_ID { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public int FUNCTIONAL_APPROVER_ID { get; set; }
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? UPDATED_TERMINAL { get; set; }

        public virtual CC_RAISE CC_RAISE_NONavigation { get; set; } = null!;
        public virtual CC_CHANGE_PLAN CHANGE_PLAN { get; set; } = null!;
        public virtual USER_INFO FUNCTIONAL_APPROVER { get; set; } = null!;
    }
}
