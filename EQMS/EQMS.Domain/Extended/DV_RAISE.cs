using EQMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class DV_RAISE
    {
        [NotMapped]
        public List<DV_ATTACHMENT> ATTACHMENTs { get; set; }

        [NotMapped]
        public ICollection<string> NotificationUsers { get; set; }
    }
}
