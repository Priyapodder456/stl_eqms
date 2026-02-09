using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_RAISE
    {
        public CC_RAISE()
        {
            CC_ATTACHMENTs = new HashSet<CC_ATTACHMENT>();
            CC_CHANGE_PLAN_ACTION_SUMMARies = new HashSet<CC_CHANGE_PLAN_ACTION_SUMMARY>();
            CC_CHANGE_PLAN_FUNC_APPROVALs = new HashSet<CC_CHANGE_PLAN_FUNC_APPROVAL>();
            CC_CHANGE_PLAN_FUNC_APPROVERs = new HashSet<CC_CHANGE_PLAN_FUNC_APPROVER>();
            CC_IMPLEMENTATION_PLAN_STATUSes = new HashSet<CC_IMPLEMENTATION_PLAN_STATUS>();
            CC_QUALITY_FINAL_APPROVALs = new HashSet<CC_QUALITY_FINAL_APPROVAL>();
            CC_REVIEW_IMPACT_ASSESSORs = new HashSet<CC_REVIEW_IMPACT_ASSESSOR>();
        }

        public int CC_RAISE_ID { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public DateTime CC_RAISE_DATE { get; set; }
        public string CC_TITLE { get; set; } = null!;
        public string? MANUFACTURING_SITE { get; set; }
        public string? LOCATION_OF_CHANGE { get; set; }
        public string? PRODUCT { get; set; }
        public string? TYPE_OF_CHANGE { get; set; }
        public string NATURE_OF_CHANGE { get; set; } = null!;
        public string? DESCRIPTION_OF_THE_CHANGE { get; set; }
        public string? JUSTIFICATION_OF_CHANGS { get; set; }
        public string? MILESTONE { get; set; }
        public int REVIEWER_ID { get; set; }
        public int RISER_ID { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }

        public virtual USER_INFO REVIEWER { get; set; } = null!;
        public virtual USER_INFO RISER { get; set; } = null!;
        public virtual CC_CHANGE_PLAN? CC_CHANGE_PLAN { get; set; }
        public virtual CC_CHANGE_PLAN_APPROVAL? CC_CHANGE_PLAN_APPROVAL { get; set; }
        public virtual CC_REVIEW? CC_REVIEW { get; set; }
        public virtual ICollection<CC_ATTACHMENT> CC_ATTACHMENTs { get; set; }
        public virtual ICollection<CC_CHANGE_PLAN_ACTION_SUMMARY> CC_CHANGE_PLAN_ACTION_SUMMARies { get; set; }
        public virtual ICollection<CC_CHANGE_PLAN_FUNC_APPROVAL> CC_CHANGE_PLAN_FUNC_APPROVALs { get; set; }
        public virtual ICollection<CC_CHANGE_PLAN_FUNC_APPROVER> CC_CHANGE_PLAN_FUNC_APPROVERs { get; set; }
        public virtual ICollection<CC_IMPLEMENTATION_PLAN_STATUS> CC_IMPLEMENTATION_PLAN_STATUSes { get; set; }
        public virtual ICollection<CC_QUALITY_FINAL_APPROVAL> CC_QUALITY_FINAL_APPROVALs { get; set; }
        public virtual ICollection<CC_REVIEW_IMPACT_ASSESSOR> CC_REVIEW_IMPACT_ASSESSORs { get; set; }
    }
}
