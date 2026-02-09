using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_CHANGE_PLAN
    {
        public CC_CHANGE_PLAN()
        {
            CC_CHANGE_PLAN_ACTION_SUMMARies = new HashSet<CC_CHANGE_PLAN_ACTION_SUMMARY>();
            CC_CHANGE_PLAN_FUNC_APPROVERs = new HashSet<CC_CHANGE_PLAN_FUNC_APPROVER>();
        }

        public int CHANGE_PLAN_ID { get; set; }
        public DateTime CHANGE_PLAN_DATE { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public string RISK_ASSESSMENT_COMMENT { get; set; } = null!;
        public int QUALITY_APPROVER_ID { get; set; }
        public DateTime? ACTION_COMPLETION_DATE { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public int? PLANNED_BY { get; set; }
        public string? UPDATED_TERMINAL { get; set; }
        public string? CAME_FROM { get; set; }
        public string? CHANGE_CATEGORY { get; set; }

        public virtual CC_RAISE CC_RAISE_NONavigation { get; set; } = null!;
        public virtual USER_INFO QUALITY_APPROVER { get; set; } = null!;
        public virtual ICollection<CC_CHANGE_PLAN_ACTION_SUMMARY> CC_CHANGE_PLAN_ACTION_SUMMARies { get; set; }
        public virtual ICollection<CC_CHANGE_PLAN_FUNC_APPROVER> CC_CHANGE_PLAN_FUNC_APPROVERs { get; set; }
    }
}
