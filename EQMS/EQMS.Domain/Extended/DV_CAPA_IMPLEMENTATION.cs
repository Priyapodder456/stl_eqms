using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class DV_CAPA_IMPLEMENTATION
    {

        [NotMapped]
        public List<DV_ATTACHMENT>? DV_ATTACHMENTs { get; set; }
        [NotMapped]
        public List<string>? NotificationUsers { get; set; }
    }
}
