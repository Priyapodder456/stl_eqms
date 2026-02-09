using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class USER_ACCESS
    {
        public decimal? SL { get; set; }
        public string? USER_NAME { get; set; }
        public string? EMAIL { get; set; }
        public string? EMPLOYEE_ID { get; set; }
        public string? USER_TYPE { get; set; }
        public string? EMPLOYEE_NAME { get; set; }
        public string? SELECT_OPTION { get; set; }
    }
}
