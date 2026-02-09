using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class DV_CAPA_ACTION_PLAN_MST
    {
        [NotMapped]
        public List<string>? NotificationUsers { get; set; }
    }
}
