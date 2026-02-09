using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class DEVIATION_USER
    {
        public string? SL { get; set; }
        public string? USER_NAME { get; set; }
        public string? EMPLOYEE_CODE { get; set; }
        public string? EMPLOYEE_NAME { get; set; }
        public string? DESIGNATION { get; set; }
        public string? DEPARTMENT { get; set; }
        public string? EMAIL { get; set; }
        public string? RAISE_DEVIATION { get; set; }
        public string? INITIAL_ASSESSMENT { get; set; }
        public string? INVESTIGATION_AND_CAPA { get; set; }
        public string? FUNTIONAL_APPROVAL { get; set; }
        public string? QUALITY_APPROVAL { get; set; }
        public string? QA_FINAL_REVIEW { get; set; }
        public string? DEVIATION_STATUS { get; set; }
    }
}
