using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_REVIEW
    {
        public CC_REVIEW()
        {
            CC_IMPACT_ASSESSMENTs = new HashSet<CC_IMPACT_ASSESSMENT>();
            CC_REVIEW_IMPACT_ASSESSORs = new HashSet<CC_REVIEW_IMPACT_ASSESSOR>();
        }

        public int REVIEW_ID { get; set; }
        public DateTime REVIEW_DATE { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public string REVIEW_COMMENT { get; set; } = null!;
        public string? REVIEW_STATUS { get; set; }
        public int? REVIEWER_ID { get; set; }
        public int? COORDINATOR_ID { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? UPDATED_TERMINAL { get; set; }
        public DateTime? START_DATE { get; set; }
        public DateTime? END_DATE { get; set; }

        public virtual CC_RAISE CC_RAISE_NONavigation { get; set; } = null!;
        public virtual USER_INFO? COORDINATOR { get; set; }
        public virtual USER_INFO? REVIEWER { get; set; }
        public virtual ICollection<CC_IMPACT_ASSESSMENT> CC_IMPACT_ASSESSMENTs { get; set; }
        public virtual ICollection<CC_REVIEW_IMPACT_ASSESSOR> CC_REVIEW_IMPACT_ASSESSORs { get; set; }
    }
}
