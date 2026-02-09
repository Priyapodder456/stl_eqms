using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class DV_QUALITY_APPROVAL
    {
        [NotMapped]
        public ICollection<string>? NotificationUsers { get; set; }
    }
}
