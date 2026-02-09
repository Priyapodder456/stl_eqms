using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class MENU_CONFIGURATION
    {
        public MENU_CONFIGURATION()
        {
            NOTIFICATION_CONFIGURATIONs = new HashSet<NOTIFICATION_CONFIGURATION>();
        }

        public int MENU_ID { get; set; }
        public string MENU_NAME { get; set; } = null!;
        public int? PARENT_MENU_ID { get; set; }
        public int? MODULE_ID { get; set; }
        public string? CONTROLLER { get; set; }
        public string? ACTION { get; set; }
        public string? HREF { get; set; }
        public int? ORDER_BY_SLNO { get; set; }
        public int? COMPANY_ID { get; set; }
        public string? STATUS { get; set; }
        public string? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? UPDATED_TERMINAL { get; set; }
        public string? AREA { get; set; }
        public string? MENU_SHOW { get; set; }

        public virtual ICollection<NOTIFICATION_CONFIGURATION> NOTIFICATION_CONFIGURATIONs { get; set; }
    }
}
