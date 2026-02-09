using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class USER_LOG
    {
        public string LOG_ID { get; set; } = null!;
        public DateTime? LOG_DATE { get; set; }
        public int? USER_ID { get; set; }
        public string? USER_TERMINAL { get; set; }
        public string? ACTIVITY_TYPE { get; set; }
        public string? ACTIVITY_TABLE { get; set; }
        public decimal? TRANSACTION_ID { get; set; }
        public string? PAGE_REF { get; set; }
        public string? LOCATION { get; set; }
        public string? DTL { get; set; }
        public int COMPANY_ID { get; set; }
        public string? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? UPDATED_TERMINAL { get; set; }
        public int? UNIT_ID { get; set; }
    }
}
