using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class COMPLAINT_INVESTIGATION
    {
        [NotMapped]
        public List<CUSTOMER_COMPLAINT_ATTACHMENT> ATTACHMENTs { get; set; }
    }
}
