using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CAPA_STATUS_REVIEW
    {
        public int ID { get; set; }
        public string? COMPLAINT_NO { get; set; }
        public string? IS_SUBMIT { get; set; }
        public int? UPDATED_BY { get; set; }
        public string? UPDATED_TERMINAL { get; set; }
        public DateTime? UPDATED_DATE { get; set; }

        public virtual CUSTOMER_COMPLAINT? COMPLAINT_NONavigation { get; set; }
    }
}
