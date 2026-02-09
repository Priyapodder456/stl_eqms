namespace EQMS.Domain.ViewModels
{
    public class DashboardStatsVM
    {
        public string Link { get; set; }
        public string Title { get; set; }
        public int Pending { get; set; }
        public int Draft { get; set; }
        public int Submitted { get; set; }
        public int Total
        {
            get
            {
                return Pending + Draft + Submitted;
            }
        }
    }
}
