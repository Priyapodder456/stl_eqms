using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class CC_IMPLEMENTATION
    {
        [NotMapped]
        public List<CC_ATTACHMENT>? CC_ATTACHMENTs { get; set; }
    }
}
