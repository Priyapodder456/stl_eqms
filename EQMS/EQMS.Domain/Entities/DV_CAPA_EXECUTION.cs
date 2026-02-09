using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DV_CAPA_EXECUTION
    {
        public int ID { get; set; }
        public string DEVIATION_NO { get; set; } = null!;
        public int? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? IS_SUBMIT { get; set; }
        public int? FINAL_REVIWER_ID { get; set; }

        public virtual DV_RAISE DEVIATION_NONavigation { get; set; } = null!;
        public virtual USER_INFO? FINAL_REVIWER { get; set; }
        public virtual USER_INFO? UPDATED_BYNavigation { get; set; }
    }
}
