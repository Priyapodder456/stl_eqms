using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class NOTIFICATION
    {
        public NOTIFICATION()
        {
             Viewers = new HashSet<string>();
        }

        [NotMapped]
        public ICollection<string> Viewers { get; set; }
    }
}
