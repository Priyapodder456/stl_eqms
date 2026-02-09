using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class NOTIFICATION_CONFIGURATION
    {
        public int ID { get; set; }
        public int MENU_ID { get; set; }
        public string? EMAILS { get; set; }
        public string? SYSTEM_NOTIFICATIONS { get; set; }

        public virtual MENU_CONFIGURATION MENU { get; set; } = null!;
    }
}
