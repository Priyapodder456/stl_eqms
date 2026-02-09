using EQMS.Report.Models;
using EQMS.Services.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace EQMS.Report.Services.Common
{
    public class BaseData
    {
        protected readonly CommonServices _commonServices = new CommonServices();
        protected readonly string connStr = ConfigurationManager.ConnectionStrings["EQMS"].ConnectionString;

        public DataTable GetPageHeaderReport(ReportParams reportParameters)
        {
            var dt = new DataTable();
            dt.Columns.Add("COMPANY_NAME");
            dt.Columns.Add("COMPANY_ADDRESS");
            dt.Columns.Add("DATE_FROM");
            dt.Columns.Add("DATE_TO");
            dt.Rows.Add();
            dt.Rows[0]["COMPANY_NAME"] = "Square Toiletries Limited";
            dt.Rows[0]["COMPANY_ADDRESS"] = "Samson Center, 43 South Avenue, Gulshan-1, Dhaka-1212";
            dt.Rows[0]["DATE_FROM"] = reportParameters.DATE_FROM;
            dt.Rows[0]["DATE_TO"] = reportParameters.DATE_TO;
            return dt;
        }
    }
}