using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_FUNCTIONAL_APPROVAL
    {
        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public string? COMMENTS { get; set; }
        public string? STATUS { get; set; }
        public int? APPROVED_BY { get; set; }
        public DateTime? APPROVE_DATE { get; set; }
        public string? IS_SUBMIT { get; set; }

        public virtual USER_INFO? APPROVED_BYNavigation { get; set; }
        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
    }
}
