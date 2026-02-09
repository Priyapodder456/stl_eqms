using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class USER_TYPE
    {
        public int ID { get; set; }
        public string TYPE_NAME { get; set; } = null!;
    }
}
