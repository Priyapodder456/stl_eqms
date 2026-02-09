using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EQMS.Report.Models
{
    public class ReportParams
    {
        public int REPORT_ID { get; set; }
        public string ID { get; set; }
        public string INVESTIGATION_ID { get; set; }
        public string COMPLAINT_NO { get; set; }
        public string RAISE_NO { get; set; }
        public string DATE_FROM { get; set; }
        public string DATE_TO { get; set; }
        public string SECRET_KEY { get; set; }
        public string USER_NAME { get; set; }
        public string SUBMIT_STATUS { get; set; }
        public string DEVIATION_AREA { get; set; }
        public string MARKET { get; set; }
        public string CLASSIFICATION { get; set; }
        public string LOCATION { get; set; }
        public string DEVIATION_NO { get; set; }
    }
}