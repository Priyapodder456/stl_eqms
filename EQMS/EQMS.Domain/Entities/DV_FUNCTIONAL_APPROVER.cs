using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_FUNCTIONAL_APPROVER
    {
        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public int APPROVER_ID { get; set; }
        public int INVESTIGATION_ID { get; set; }

        public virtual USER_INFO APPROVER { get; set; } = null!;
        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
        public virtual DV_INVESTIGATION INVESTIGATION { get; set; } = null!;
    }
}
