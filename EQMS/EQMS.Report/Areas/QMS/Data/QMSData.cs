using EQMS.Report.Services.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace EQMS.Report.Areas.QMS.Data
{
    public class QMSData: BaseData
    {
        public DataTable GetProductInfo()
        {
            var query = "SELECT * FROM PRODUCTION_UNIT_INFO";
            var dt = _commonServices.GetDataTable(connStr, query, _commonServices.AddParameter(new string[] { }));

            return dt;
        }
    }
}