using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Domain.ViewModels
{
    public class DashboardModel
    {
        public List<DashboardStatsVM> Complaints { get; set; }
        public List<DashboardStatsVM> ChangeControls { get; set; }
        public List<DashboardStatsVM> Deviations { get; set; }
    }
}
