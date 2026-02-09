using System.ComponentModel.DataAnnotations.Schema;

namespace EQMS.Domain.Entities
{
    public partial class CAPA_STATUS_REVIEW
    {

        [NotMapped]
        public List<CA_PA> CapaList { get; set; } = new List<CA_PA>();
    }
}
