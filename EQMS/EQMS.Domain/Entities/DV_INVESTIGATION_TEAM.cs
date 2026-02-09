using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_INVESTIGATION_TEAM
    {
        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public int USER_ID { get; set; }
        public string INVESTIGATOR_TYPE { get; set; } = null!;

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
    }
}
