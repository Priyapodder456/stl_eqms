using System;
using System.Collections.Generic;
using System.Text;

namespace EQMS.Domain.Common
{
   
    public class QueryPattern
    {

        /// <summary>
        /// SQL Statements
        /// </summary>
        public string Query { get; set; }

        /// <summary>
        /// Parameter List
        /// </summary>
        public List<Dictionary<string, string>> Parameters { get; set; } = new List<Dictionary<string, string>>();
        public List<Dictionary<string, string[]>> ArrayParameters { get; set; } = new List<Dictionary<string, string[]>>();
        public int NoOfRecords { get; set; }
    }
}
