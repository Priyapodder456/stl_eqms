using EQMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class DV_QA_EVALUATION
    {
        [NotMapped]
        public virtual ICollection<DV_INVESTIGATION_TEAM> DV_INVESTIGATION_TEAMs { get; set; }
        [NotMapped]
        public ICollection<string>? NotificationUsers { get; set; }
    }
}
