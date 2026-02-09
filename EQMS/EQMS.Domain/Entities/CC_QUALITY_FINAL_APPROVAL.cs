using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_QUALITY_FINAL_APPROVAL
    {
        public int QUALITY_FINAL_APPROVAL_ID { get; set; }
        public DateTime QUALITY_FINAL_APPROVAL_DATE { get; set; }
        public string CC_RAISE_NO { get; set; } = null!;
        public string REVIEW_SUMMARY { get; set; } = null!;
        public string REVIEW_STATUS { get; set; } = null!;
        public int REVIEWER_ID { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public int? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }

        public virtual CC_RAISE CC_RAISE_NONavigation { get; set; } = null!;
        public virtual USER_INFO REVIEWER { get; set; } = null!;
    }
}
