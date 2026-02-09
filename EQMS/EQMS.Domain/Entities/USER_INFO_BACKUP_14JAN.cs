using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class USER_INFO_BACKUP_14JAN
    {
        public int? USER_ID { get; set; }
        public string? EMAIL { get; set; }
        public string? USER_NAME { get; set; }
        public string? USER_PASSWORD { get; set; }
        public string? USER_TYPE_ID { get; set; }
        public int? DEPOT_ID { get; set; }
        public int? COMPANY_ID { get; set; }
        public string? UNIQUEACCESSKEY { get; set; }
        public string? STATUS { get; set; }
        public string? ENTERED_BY { get; set; }
        public DateTime? ENTERED_DATE { get; set; }
        public string? ENTERED_TERMINAL { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public string? UPDATED_TERMINAL { get; set; }
        public string? DESIGNATION { get; set; }
        public string? EMPLOYEE_ID { get; set; }
        public string? EMPLOYEE_NAME { get; set; }
        public string? DEPARTMENT { get; set; }
    }
}
