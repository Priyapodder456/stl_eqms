using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CUSTOMER_COMPLAINT
    {
        public CUSTOMER_COMPLAINT()
        {
            CA_PAs = new HashSet<CA_PA>();
            CC_GROUPs = new HashSet<CC_GROUP>();
            COMPLAINT_INVESTIGATIONs = new HashSet<COMPLAINT_INVESTIGATION>();
            COMPLAINT_INVESTIGATORs = new HashSet<COMPLAINT_INVESTIGATOR>();
            CUSTOMER_COMPLAINT_ATTACHMENTs = new HashSet<CUSTOMER_COMPLAINT_ATTACHMENT>();
            CUSTOMER_COMPLAINT_CC_BACKs = new HashSet<CUSTOMER_COMPLAINT_CC_BACK>();
            FUNCTIONAL_APPROVALs = new HashSet<FUNCTIONAL_APPROVAL>();
            FUNCTIONAL_APPROVERs = new HashSet<FUNCTIONAL_APPROVER>();
            QUALITY_APROVALs = new HashSet<QUALITY_APROVAL>();
        }

        public string COMPLAINT_NO { get; set; } = null!;
        public DateTime? COMPLAINT_DATE { get; set; }
        public string TITLE_OF_COMPLAINT { get; set; } = null!;
        public DateTime? COMPLAINT_RECEIVE_DATE { get; set; }
        public string? PRODUCT_CODE { get; set; }
        public string? BATCH_NO { get; set; }
        public string? NATURE_OF_COMPLAINT_CODE { get; set; }
        public string? MANUFACTURING_SITE_CODE { get; set; }
        public string? COMPLAINT_DETAILS { get; set; }
        public int? RAISE_BY { get; set; }
        public string? COMPLAINT_RECEIVE_FROM { get; set; }
        public string? REVIEW_STATUS { get; set; }
        public string? IS_SUBMIT { get; set; }
        public int? SEND_TO { get; set; }
        public string? IS_CANCELED { get; set; }

        public virtual MANUFACTURING_SITE_INFO? MANUFACTURING_SITE_CODENavigation { get; set; }
        public virtual NATURE_OF_COMPLAINT_INFO? NATURE_OF_COMPLAINT_CODENavigation { get; set; }
        public virtual USER_INFO? SEND_TONavigation { get; set; }
        public virtual CAPA_STATUS_REVIEW? CAPA_STATUS_REVIEW { get; set; }
        public virtual COMPLAINT_REVIEW? COMPLAINT_REVIEW { get; set; }
        public virtual COMPLAINT_REVIEW_ASSESMENT? COMPLAINT_REVIEW_ASSESMENT { get; set; }
        public virtual QUALITY_APPROVER? QUALITY_APPROVER { get; set; }
        public virtual ICollection<CA_PA> CA_PAs { get; set; }
        public virtual ICollection<CC_GROUP> CC_GROUPs { get; set; }
        public virtual ICollection<COMPLAINT_INVESTIGATION> COMPLAINT_INVESTIGATIONs { get; set; }
        public virtual ICollection<COMPLAINT_INVESTIGATOR> COMPLAINT_INVESTIGATORs { get; set; }
        public virtual ICollection<CUSTOMER_COMPLAINT_ATTACHMENT> CUSTOMER_COMPLAINT_ATTACHMENTs { get; set; }
        public virtual ICollection<CUSTOMER_COMPLAINT_CC_BACK> CUSTOMER_COMPLAINT_CC_BACKs { get; set; }
        public virtual ICollection<FUNCTIONAL_APPROVAL> FUNCTIONAL_APPROVALs { get; set; }
        public virtual ICollection<FUNCTIONAL_APPROVER> FUNCTIONAL_APPROVERs { get; set; }
        public virtual ICollection<QUALITY_APROVAL> QUALITY_APROVALs { get; set; }
    }
}
