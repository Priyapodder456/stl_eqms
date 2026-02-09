using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_CAPA_PLAN
    {
        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public string ACTION { get; set; } = null!;
        public int? RESPONSIBILITY { get; set; }
        public DateTime? TARGET_DATE { get; set; }
        public string? REMARKS { get; set; }
        public string? STATUS { get; set; }
        public DateTime? COMPLETION_DATE { get; set; }
        public string? TYPE { get; set; }
        public int? INVESTIGATION_ID { get; set; }

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
        public virtual DV_INVESTIGATION? INVESTIGATION { get; set; }
    }
}
