using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class COMPLAINT_REVIEW
    {
        public COMPLAINT_REVIEW()
        {
            COMPLAINT_INVESTIGATORs = new HashSet<COMPLAINT_INVESTIGATOR>();
        }
        [NotMapped]
        public List<CUSTOMER_COMPLAINT_ATTACHMENT> ATTACHMENTs { get; set; }
        [NotMapped]
        public virtual ICollection<COMPLAINT_INVESTIGATOR> COMPLAINT_INVESTIGATORs { get; set; }
    }
}
