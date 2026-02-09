using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.ViewModels.QMS
{
    public class ComplaintVM
    {
        public string COMPLAINT_NO { get; set; }
        public string TITLE_OF_COMPLAINT { get; set; }
        public string PRODUCT_NAME { get; set; }
        public int SEND_TO { get; set; }
        public int RAISE_BY { get; set; }
    }
}
