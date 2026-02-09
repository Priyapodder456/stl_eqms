using System;
using System.Collections.Generic;

namespace EQMS.Domain.Entities
{
    public partial class RAISE_CHANGE
    {
        public string? CHANGE_NO { get; set; }
        public DateTime? CHANGE_DATE { get; set; }
        public string TITLE_OF_CHANGE { get; set; } = null!;
        public string? TYPE_OF_CHANGE { get; set; }
        public string? CHANGING_OBJECT { get; set; }
        public string? PRODUCT_CODE { get; set; }
    }
}
