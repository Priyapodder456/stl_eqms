using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_RAISE
    {
        public DV_RAISE()
        {
            DV_ATTACHMENTs = new HashSet<DV_ATTACHMENT>();
            DV_CAPA_PLANs = new HashSet<DV_CAPA_PLAN>();
            DV_FUNCTIONAL_APPROVALs = new HashSet<DV_FUNCTIONAL_APPROVAL>();
            DV_FUNCTIONAL_APPROVERs = new HashSet<DV_FUNCTIONAL_APPROVER>();
            DV_INITIAL_ASSESSMENTs = new HashSet<DV_INITIAL_ASSESSMENT>();
            DV_ROOT_CAUSE_ANALYSIs = new HashSet<DV_ROOT_CAUSE_ANALYSI>();
        }

        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public int RAISE_BY { get; set; }
        public string TITLE_OF_DEVIATION { get; set; } = null!;
        public string? CLASSIFICATION { get; set; }
        public string? DESCRIPTION { get; set; }
        public DateTime? OCCURRENCE_DATE { get; set; }
        public DateTime? RAISED_DATE { get; set; }
        public string? DEVIATION_TYPE { get; set; }
        public string? FACTORY { get; set; }
        public string? DEPARTMENT { get; set; }
        public string? PRODUCT_CODE { get; set; }
        public decimal? QUANTITY { get; set; }
        public string? BATCH_NO { get; set; }
        public DateTime? MFG_DATE { get; set; }
        public DateTime? EXP_DATE { get; set; }
        public string? MANUFACTURED_BY { get; set; }
        public string? UNIT { get; set; }
        public string? IMMEDIATE_ACTION { get; set; }
        public decimal? ASSIGNED_TO { get; set; }
        public string? IS_SUBMIT { get; set; }
        public string? SUPPLIER { get; set; }
        public string? CONTRACT_MANUFACTURER { get; set; }

        public virtual DV_CAPA_EXECUTION? DV_CAPA_EXECUTION { get; set; }
        public virtual DV_IMMEDIATE_ACTION? DV_IMMEDIATE_ACTION { get; set; }
        public virtual DV_IMPACT_ASSESSMENT? DV_IMPACT_ASSESSMENT { get; set; }
        public virtual DV_INVESTIGATION? DV_INVESTIGATION { get; set; }
        public virtual DV_INVESTIGATION_TEAM? DV_INVESTIGATION_TEAM { get; set; }
        public virtual DV_QA_EVALUATION? DV_QA_EVALUATION { get; set; }
        public virtual DV_QA_FINAL_REVIEW? DV_QA_FINAL_REVIEW { get; set; }
        public virtual DV_QUALITY_APPROVAL? DV_QUALITY_APPROVAL { get; set; }
        public virtual ICollection<DV_ATTACHMENT> DV_ATTACHMENTs { get; set; }
        public virtual ICollection<DV_CAPA_PLAN> DV_CAPA_PLANs { get; set; }
        public virtual ICollection<DV_FUNCTIONAL_APPROVAL> DV_FUNCTIONAL_APPROVALs { get; set; }
        public virtual ICollection<DV_FUNCTIONAL_APPROVER> DV_FUNCTIONAL_APPROVERs { get; set; }
        public virtual ICollection<DV_INITIAL_ASSESSMENT> DV_INITIAL_ASSESSMENTs { get; set; }
        public virtual ICollection<DV_ROOT_CAUSE_ANALYSI> DV_ROOT_CAUSE_ANALYSIs { get; set; }
    }
}
