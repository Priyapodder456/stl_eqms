using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class EMAIL_GROUP_MST
    {
        public EMAIL_GROUP_MST()
        {
            CC_GROUPs = new HashSet<CC_GROUP>();
            EMAIL_GROUP_DTLs = new HashSet<EMAIL_GROUP_DTL>();
        }

        public int MST_ID { get; set; }
        public string NAME { get; set; } = null!;

        public virtual ICollection<CC_GROUP> CC_GROUPs { get; set; }
        public virtual ICollection<EMAIL_GROUP_DTL> EMAIL_GROUP_DTLs { get; set; }
    }
}
