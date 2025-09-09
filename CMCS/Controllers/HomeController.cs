using Microsoft.AspNetCore.Mvc;
using CMCS.Models;

namespace CMCS.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Mock user for demo - in real app, get from authentication
            var userRole = UserRole.Lecturer;
            var userName = GetUserName(userRole);

            var viewModel = new DashboardViewModel
            {
                UserRole = userRole,
                UserName = userName,
                Stats = GetDashboardStats(userRole),
                RecentActivities = GetRecentActivities(userRole)
            };

            return View(viewModel);
        }

        private string GetUserName(UserRole role)
        {
            return role switch
            {
                UserRole.Lecturer => "Dr. Sarah Johnson",
                UserRole.Coordinator => "Prof. Michael Thompson",
                UserRole.Manager => "Dr. Lisa Anderson",
                _ => "User"
            };
        }

        private List<DashboardStat> GetDashboardStats(UserRole role)
        {
            if (role == UserRole.Lecturer)
            {
                return new List<DashboardStat>
                {
                    new DashboardStat { Title = "Total Claims Submitted", Value = "12", Description = "This academic year", Icon = "📄", Trend = "+3 from last month" },
                    new DashboardStat { Title = "Total Earnings", Value = "R 48,600", Description = "Current year to date", Icon = "💰", Trend = "+R 4,200 this month" },
                    new DashboardStat { Title = "Pending Approval", Value = "2", Description = "Awaiting review", Icon = "⏱️", Trend = "2 claims in queue" },
                    new DashboardStat { Title = "Approval Rate", Value = "95%", Description = "Claims approved", Icon = "✅", Trend = "+2% improvement" }
                };
            }

            return new List<DashboardStat>
            {
                new DashboardStat { Title = "Total Claims", Value = "156", Description = "This month", Icon = "📄", Trend = "+12% from last month" },
                new DashboardStat { Title = "Active Lecturers", Value = "24", Description = "Independent contractors", Icon = "👥", Trend = "+2 new this month" },
                new DashboardStat { Title = "Pending Review", Value = "8", Description = "Requires approval", Icon = "⏱️", Trend = "Average 2-day turnaround" },
                new DashboardStat { Title = "Total Budget", Value = "R 1,240,800", Description = "Monthly allocation", Icon = "💰", Trend = "82% utilized" }
            };
        }

        private List<RecentActivity> GetRecentActivities(UserRole role)
        {
            if (role == UserRole.Lecturer)
            {
                return new List<RecentActivity>
                {
                    new RecentActivity { Action = "Claim submitted", Time = "2 hours ago", Status = "pending" },
                    new RecentActivity { Action = "Claim approved", Time = "1 day ago", Status = "approved" },
                    new RecentActivity { Action = "Document uploaded", Time = "3 days ago", Status = "completed" },
                    new RecentActivity { Action = "Claim submitted", Time = "1 week ago", Status = "approved" }
                };
            }

            return new List<RecentActivity>
            {
                new RecentActivity { Action = "Claim reviewed by Dr. Smith", Time = "30 minutes ago", Status = "approved" },
                new RecentActivity { Action = "New lecturer onboarded", Time = "2 hours ago", Status = "completed" },
                new RecentActivity { Action = "Batch approval completed", Time = "4 hours ago", Status = "completed" },
                new RecentActivity { Action = "Monthly report generated", Time = "1 day ago", Status = "completed" }
            };
        }
    }
}