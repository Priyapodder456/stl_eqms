using System;
using System.Collections.Generic;
using System.Text;

namespace EQMS.Domain.Common
{
    public class ReportParams
    {
        public int REPORT_ID { get; set; }
        public string ID { get; set; }
        public string? INVESTIGATION_ID { get; set; }
        public string? CC_RAISE_NO { get; set; }
        public string? COMPLAINT_NO { get; set; }
        public string? RAISE_NO { get; set; }
        public DateTime? DATE_FROM { get; set; }
        public DateTime? DATE_TO { get; set; }
        public int? BRAND_ID { get; set; }
        public string? PRODUCT_CODE { get; set; }
        public string? PRODUCT { get; set; }
        public string? MANUFACTURING_SITE { get; set; }
        public string? NATURE_OF_COMPLAINT_CODE { get; set; }
        public string? MANUFACTURING_SITE_CODE { get; set; }
        public string? NATURE_OF_CHANGE { get; set; }
        public string? SECRET_KEY { get; set; }
        public string? USER_NAME { get; set; }
        public string? USER_ID { get; set; }
        public string? SUBMIT_STATUS { get; set; }
        public string? DEVIATION_AREA { get; set; }
        public string? MARKET { get; set; }
        public string? CLASSIFICATION { get; set; }
        public string? LOCATION { get; set; }
        public string DEVIATION_NO { get; set; }
    }
}
