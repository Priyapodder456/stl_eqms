using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class USER_INFO
    {
        public USER_INFO()
        {
            CA_PAs = new HashSet<CA_PA>();
            CC_ATTACHMENTs = new HashSet<CC_ATTACHMENT>();
            CC_CHANGE_PLAN_APPROVALs = new HashSet<CC_CHANGE_PLAN_APPROVAL>();
            CC_CHANGE_PLAN_FUNC_APPROVALs = new HashSet<CC_CHANGE_PLAN_FUNC_APPROVAL>();
            CC_CHANGE_PLAN_FUNC_APPROVERs = new HashSet<CC_CHANGE_PLAN_FUNC_APPROVER>();
            CC_CHANGE_PLANs = new HashSet<CC_CHANGE_PLAN>();
            CC_IMPLEMENTATIONIMPLEMENTED_Bies = new HashSet<CC_IMPLEMENTATION>();
            CC_IMPLEMENTATIONQUALITY_FINAL_APPROVERs = new HashSet<CC_IMPLEMENTATION>();
            CC_QUALITY_FINAL_APPROVALs = new HashSet<CC_QUALITY_FINAL_APPROVAL>();
            CC_RAISEREVIEWERs = new HashSet<CC_RAISE>();
            CC_RAISERISERs = new HashSet<CC_RAISE>();
            CC_REVIEWCOORDINATORs = new HashSet<CC_REVIEW>();
            CC_REVIEWREVIEWERs = new HashSet<CC_REVIEW>();
            CC_REVIEW_IMPACT_ASSESSORs = new HashSet<CC_REVIEW_IMPACT_ASSESSOR>();
            COMPLAINT_INVESTIGATIONs = new HashSet<COMPLAINT_INVESTIGATION>();
            COMPLAINT_INVESTIGATORs = new HashSet<COMPLAINT_INVESTIGATOR>();
            COMPLAINT_REVIEW_ASSESMENTASSESMENT_BYNavigations = new HashSet<COMPLAINT_REVIEW_ASSESMENT>();
            COMPLAINT_REVIEW_ASSESMENTREVIEWED_BYNavigations = new HashSet<COMPLAINT_REVIEW_ASSESMENT>();
            COMPLAINT_REVIEWs = new HashSet<COMPLAINT_REVIEW>();
            CUSTOMER_COMPLAINT_CC_BACKs = new HashSet<CUSTOMER_COMPLAINT_CC_BACK>();
            CUSTOMER_COMPLAINTs = new HashSet<CUSTOMER_COMPLAINT>();
            DV_CAPA_EXECUTIONFINAL_REVIWERs = new HashSet<DV_CAPA_EXECUTION>();
            DV_CAPA_EXECUTIONUPDATED_BYNavigations = new HashSet<DV_CAPA_EXECUTION>();
            DV_FUNCTIONAL_APPROVALs = new HashSet<DV_FUNCTIONAL_APPROVAL>();
            DV_FUNCTIONAL_APPROVERs = new HashSet<DV_FUNCTIONAL_APPROVER>();
            DV_INVESTIGATIONs = new HashSet<DV_INVESTIGATION>();
            DV_QUALITY_APPROVALs = new HashSet<DV_QUALITY_APPROVAL>();
            EMAIL_GROUP_DTLs = new HashSet<EMAIL_GROUP_DTL>();
            FUNCTIONAL_APPROVERs = new HashSet<FUNCTIONAL_APPROVER>();
            QUALITY_APPROVERs = new HashSet<QUALITY_APPROVER>();
            QUALITY_APROVALs = new HashSet<QUALITY_APROVAL>();
        }

        public int USER_ID { get; set; }
        public string? EMAIL { get; set; }
        public string? USER_NAME { get; set; }
        public string? USER_PASSWORD { get; set; }
        public string? USER_TYPE_ID { get; set; }
        public int? DEPOT_ID { get; set; }
        public int? COMPANY_ID { get; set; }
        public string? UNIQUEACCESSKEY { get; set; }
        public string? STATUS { get; set; }
        public string? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? UPDATED_TERMINAL { get; set; }
        public string? DESIGNATION { get; set; }
        public string? EMPLOYEE_ID { get; set; }
        public string? EMPLOYEE_NAME { get; set; }
        public string? DEPARTMENT { get; set; }

        public virtual ICollection<CA_PA> CA_PAs { get; set; }
        public virtual ICollection<CC_ATTACHMENT> CC_ATTACHMENTs { get; set; }
        public virtual ICollection<CC_CHANGE_PLAN_APPROVAL> CC_CHANGE_PLAN_APPROVALs { get; set; }
        public virtual ICollection<CC_CHANGE_PLAN_FUNC_APPROVAL> CC_CHANGE_PLAN_FUNC_APPROVALs { get; set; }
        public virtual ICollection<CC_CHANGE_PLAN_FUNC_APPROVER> CC_CHANGE_PLAN_FUNC_APPROVERs { get; set; }
        public virtual ICollection<CC_CHANGE_PLAN> CC_CHANGE_PLANs { get; set; }
        public virtual ICollection<CC_IMPLEMENTATION> CC_IMPLEMENTATIONIMPLEMENTED_Bies { get; set; }
        public virtual ICollection<CC_IMPLEMENTATION> CC_IMPLEMENTATIONQUALITY_FINAL_APPROVERs { get; set; }
        public virtual ICollection<CC_QUALITY_FINAL_APPROVAL> CC_QUALITY_FINAL_APPROVALs { get; set; }
        public virtual ICollection<CC_RAISE> CC_RAISEREVIEWERs { get; set; }
        public virtual ICollection<CC_RAISE> CC_RAISERISERs { get; set; }
        public virtual ICollection<CC_REVIEW> CC_REVIEWCOORDINATORs { get; set; }
        public virtual ICollection<CC_REVIEW> CC_REVIEWREVIEWERs { get; set; }
        public virtual ICollection<CC_REVIEW_IMPACT_ASSESSOR> CC_REVIEW_IMPACT_ASSESSORs { get; set; }
        public virtual ICollection<COMPLAINT_INVESTIGATION> COMPLAINT_INVESTIGATIONs { get; set; }
        public virtual ICollection<COMPLAINT_INVESTIGATOR> COMPLAINT_INVESTIGATORs { get; set; }
        public virtual ICollection<COMPLAINT_REVIEW_ASSESMENT> COMPLAINT_REVIEW_ASSESMENTASSESMENT_BYNavigations { get; set; }
        public virtual ICollection<COMPLAINT_REVIEW_ASSESMENT> COMPLAINT_REVIEW_ASSESMENTREVIEWED_BYNavigations { get; set; }
        public virtual ICollection<COMPLAINT_REVIEW> COMPLAINT_REVIEWs { get; set; }
        public virtual ICollection<CUSTOMER_COMPLAINT_CC_BACK> CUSTOMER_COMPLAINT_CC_BACKs { get; set; }
        public virtual ICollection<CUSTOMER_COMPLAINT> CUSTOMER_COMPLAINTs { get; set; }
        public virtual ICollection<DV_CAPA_EXECUTION> DV_CAPA_EXECUTIONFINAL_REVIWERs { get; set; }
        public virtual ICollection<DV_CAPA_EXECUTION> DV_CAPA_EXECUTIONUPDATED_BYNavigations { get; set; }
        public virtual ICollection<DV_FUNCTIONAL_APPROVAL> DV_FUNCTIONAL_APPROVALs { get; set; }
        public virtual ICollection<DV_FUNCTIONAL_APPROVER> DV_FUNCTIONAL_APPROVERs { get; set; }
        public virtual ICollection<DV_INVESTIGATION> DV_INVESTIGATIONs { get; set; }
        public virtual ICollection<DV_QUALITY_APPROVAL> DV_QUALITY_APPROVALs { get; set; }
        public virtual ICollection<EMAIL_GROUP_DTL> EMAIL_GROUP_DTLs { get; set; }
        public virtual ICollection<FUNCTIONAL_APPROVER> FUNCTIONAL_APPROVERs { get; set; }
        public virtual ICollection<QUALITY_APPROVER> QUALITY_APPROVERs { get; set; }
        public virtual ICollection<QUALITY_APROVAL> QUALITY_APROVALs { get; set; }
    }
}
