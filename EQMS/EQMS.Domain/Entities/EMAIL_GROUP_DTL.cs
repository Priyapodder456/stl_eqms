using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class EMAIL_GROUP_DTL
    {
        public int DTL_ID { get; set; }
        public int MST_ID { get; set; }
        public int? USER_ID { get; set; }
        public string EMAIL { get; set; } = null!;

        public virtual EMAIL_GROUP_MST MST { get; set; } = null!;
        public virtual USER_INFO? USER { get; set; }
    }
}
