using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CC_GROUP
    {
        public int ID { get; set; }
        public string COMPLAINT_NO { get; set; } = null!;
        public int GROUP_ID { get; set; }

        public virtual CUSTOMER_COMPLAINT COMPLAINT_NONavigation { get; set; } = null!;
        public virtual EMAIL_GROUP_MST GROUP { get; set; } = null!;
    }
}
