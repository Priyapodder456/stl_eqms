using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.Entities
{
    public partial class EMPLOYEE_INFO
    {
        [NotMapped]
        public int? USER_ID { get; set; }
    }
}
