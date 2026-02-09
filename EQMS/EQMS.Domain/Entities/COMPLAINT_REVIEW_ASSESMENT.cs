using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class COMPLAINT_REVIEW_ASSESMENT
    {
        public int ID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }
        public string COMPLAINT_NO { get; set; } = null!;
        public string? COMMENTS { get; set; }
        public string? STATUS { get; set; }
        public string? IS_SUBMIT { get; set; }
        public string ASSESMENT_COMMENT { get; set; } = null!;
        public string? COMPLAINT_CATEGORY { get; set; }
        public string? IMMEDIATE_ACTION { get; set; }
        public int? ASSESMENT_BY { get; set; }
        public int? REVIEWED_BY { get; set; }
        public DateTime? SUBMIT_DATE { get; set; }

        public virtual USER_INFO? ASSESMENT_BYNavigation { get; set; }
        public virtual CUSTOMER_COMPLAINT COMPLAINT_NONavigation { get; set; } = null!;
        public virtual USER_INFO? REVIEWED_BYNavigation { get; set; }
    }
}
