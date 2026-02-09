using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_CHANGE_PLAN_FUNC_APPROVAL
    {
        public int CHANGE_PLAN_FUC_APPROVAL_ID { get; set; }
        public DateTime? CHANGE_PLAN_FUC_APPROVAL_DATE { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public int FUNCTIONAL_APPROVER_ID { get; set; }
        public string FUNCTIONAL_APPROVAL_STATUS { get; set; } = null!;
        public string FUNCTIONAL_APPROVAL_COMMENT { get; set; } = null!;
        public string IS_SUBMIT { get; set; } = null!;
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }

        public virtual CC_RAISE CC_RAISE_NONavigation { get; set; } = null!;
        public virtual USER_INFO FUNCTIONAL_APPROVER { get; set; } = null!;
    }
}
