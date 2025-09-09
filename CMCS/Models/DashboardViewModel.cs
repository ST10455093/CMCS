namespace CMCS.Models
{
    public class DashboardViewModel
    {
        public UserRole UserRole { get; set; }
        public string UserName { get; set; }
        public List<DashboardStat> Stats { get; set; } = new List<DashboardStat>();
        public List<RecentActivity> RecentActivities { get; set; } = new List<RecentActivity>();
    }

    public class DashboardStat
    {
        public string Title { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Trend { get; set; }
    }

    public class RecentActivity
    {
        public string Action { get; set; }
        public string Time { get; set; }
        public string Status { get; set; }
    }
}