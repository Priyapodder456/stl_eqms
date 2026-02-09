using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_QA_FINAL_REVIEW
    {
        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public int APPROVED_BY { get; set; }
        public DateTime APPROVED_DATE { get; set; }
        public string STATUS { get; set; } = null!;
        public string? COMMENTS { get; set; }
        public string IS_SUBMIT { get; set; } = null!;
        public DateTime ENTRY_DATE { get; set; }

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
    }
}
