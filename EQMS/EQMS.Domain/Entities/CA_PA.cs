using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class CA_PA
    {
        public int ID { get; set; }
        public string? COMPLAINT_NO { get; set; }
        public int? INVESTIGATION_ID { get; set; }
        public string? ACTION { get; set; }
        public int? RESPONSIBILITY { get; set; }
        public DateTime? TARGET_DATE { get; set; }
        public string? TYPE { get; set; }
        public string? STATUS { get; set; }
        public string? REVIEW_COMMENT { get; set; }
        public DateTime? CLOSER_DATE { get; set; }
        public string? REMARKS { get; set; }
        public string? IS_SUBMIT { get; set; }
        public int? UPDATED_BY { get; set; }
        public string? UPDATED_TERMINAL { get; set; }
        public DateTime? UPDATED_DATE { get; set; }

        public virtual CUSTOMER_COMPLAINT? COMPLAINT_NONavigation { get; set; }
        public virtual COMPLAINT_INVESTIGATION? INVESTIGATION { get; set; }
        public virtual USER_INFO? RESPONSIBILITYNavigation { get; set; }
    }
}
