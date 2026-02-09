using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_INVESTIGATION
    {
        public DV_INVESTIGATION()
        {
            DV_CAPA_PLANs = new HashSet<DV_CAPA_PLAN>();
            DV_FUNCTIONAL_APPROVERs = new HashSet<DV_FUNCTIONAL_APPROVER>();
        }

        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public string INVESTIGATION_DETAILS { get; set; } = null!;
        public int INVESTIGATE_BY { get; set; }
        public DateTime INVESTIGATION_DATE { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public DateTime ENTRY_DATE { get; set; }
        public string? INVESTIGATION_FINDINGS { get; set; }
        public string? ROOT_CAUSE_ANALYSIS { get; set; }
        public string? RISK_ASSESSMENT { get; set; }
        public int? QUALITY_APPROVER_ID { get; set; }

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
        public virtual USER_INFO? QUALITY_APPROVER { get; set; }
        public virtual ICollection<DV_CAPA_PLAN> DV_CAPA_PLANs { get; set; }
        public virtual ICollection<DV_FUNCTIONAL_APPROVER> DV_FUNCTIONAL_APPROVERs { get; set; }
    }
}
