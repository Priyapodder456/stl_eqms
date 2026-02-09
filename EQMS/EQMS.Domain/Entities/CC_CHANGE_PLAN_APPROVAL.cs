using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_CHANGE_PLAN_APPROVAL
    {
        public int CHANGE_PLAN_APPROVAL_ID { get; set; }
        public DateTime CHANGE_PLAN_APPROVAL_DATE { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public int QUALITY_APPROVER_ID { get; set; }
        public string QUALITY_APPROVAL_STATUS { get; set; } = null!;
        public string QUALITY_APPROVAL_COMMENT { get; set; } = null!;
        public string? IS_SUBMIT { get; set; }
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? UPDATED_TERMINAL { get; set; }

        public virtual CC_RAISE CC_RAISE_NONavigation { get; set; } = null!;
        public virtual USER_INFO QUALITY_APPROVER { get; set; } = null!;
        public virtual CC_IMPLEMENTATION? CC_IMPLEMENTATION { get; set; }
    }
}
