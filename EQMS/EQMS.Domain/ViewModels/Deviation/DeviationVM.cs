using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.ViewModels.Deviation
{
    public class DeviationVM
    {
        public string DEVIATION_NO { get; set; }
        public string TITLE_OF_DEVIATION { get; set; }
        public int SEND_TO { get; set; }
        public int RAISE_BY { get; set; }
        public string EMAIL {  get; set; }
    }
}
