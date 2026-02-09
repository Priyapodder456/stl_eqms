using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class COMPLAINT_INVESTIGATION
    {
        public COMPLAINT_INVESTIGATION()
        {
            CA_PAs = new HashSet<CA_PA>();
            CUSTOMER_COMPLAINT_ATTACHMENTs = new HashSet<CUSTOMER_COMPLAINT_ATTACHMENT>();
            FUNCTIONAL_APPROVERs = new HashSet<FUNCTIONAL_APPROVER>();
            QUALITY_APPROVERs = new HashSet<QUALITY_APPROVER>();
        }

        public int ID { get; set; }
        public DateTime? ENTRY_DATE { get; set; }
        public string COMPLAINT_NO { get; set; } = null!;
        public string? INVESTIGATION_DETAILS { get; set; }
        public string? ROOT_CAUSE { get; set; }
        public int? INVESTIGATED_BY { get; set; }
        public string? IS_SUBMIT { get; set; }
        public DateTime? SUBMIT_DATE { get; set; }
        public string? INVESTIGATION_RESULT { get; set; }
        public string? RISK_ASSESSMENT { get; set; }
        public string? REINVESTIGATION_FROM { get; set; }

        public virtual CUSTOMER_COMPLAINT COMPLAINT_NONavigation { get; set; } = null!;
        public virtual USER_INFO? INVESTIGATED_BYNavigation { get; set; }
        public virtual ICollection<CA_PA> CA_PAs { get; set; }
        public virtual ICollection<CUSTOMER_COMPLAINT_ATTACHMENT> CUSTOMER_COMPLAINT_ATTACHMENTs { get; set; }
        public virtual ICollection<FUNCTIONAL_APPROVER> FUNCTIONAL_APPROVERs { get; set; }
        public virtual ICollection<QUALITY_APPROVER> QUALITY_APPROVERs { get; set; }
    }
}
