using PeopleFirst.Api.Models;

namespace PeopleFirst.Api.Services;

public interface IDashboardService
{
    DashboardResponse GetDashboard();
}

public sealed class DashboardService : IDashboardService
{
    public DashboardResponse GetDashboard()
    {
        return new DashboardResponse(
            Metrics:
            [
                new("Total Employees", "248", "↑ 12%", "👥", "blue"),
                new("Active OKRs", "42", "↑ 8%", "🎯", "purple"),
                new("Feedback Received", "156", "↑ 15%", "💬", "orange"),
                new("Badges Awarded", "89", "↑ 7%", "🏅", "gold")
            ],
            Okrs:
            [
                new("Improve customer satisfaction", "Company OKR · Ends in 45 days", 68, "On Track", "purple", "🚀"),
                new("Grow recurring revenue", "Company OKR · Ends in 45 days", 54, "On Track", "green", "📈"),
                new("Build high performing teams", "Company OKR · Ends in 45 days", 72, "At Risk", "orange", "⭐"),
                new("Enhance product innovation", "Company OKR · Ends in 45 days", 38, "Behind", "blue", "💡")
            ],
            FeedbackScore: "4.6",
            FeedbackChange: "0.4",
            FeedbackSummary:
            [
                new("Excellent", 98, 86, "green"),
                new("Good", 42, 48, "blue"),
                new("Neutral", 10, 15, "gold"),
                new("Needs improvement", 6, 8, "red")
            ],
            RecentFeedback: new("Dianne Russell", "Product Team", "DW", "Great support from the team and clear communication throughout the project.", "2 days ago"),
            Badges:
            [
                new("Collaboration Champ", "★", "purple"),
                new("Growth Mindset", "🌿", "green"),
                new("Goal Getter", "🎯", "orange"),
                new("Above & Beyond", "💎", "blue"),
                new("Problem Solver", "💡", "gold")
            ],
            BadgesThisMonth: 89,
            Recognition: new("Jacob Jones", "Sales Team", "Cameron Williamson", "2 hours ago", "Thank you for going above and beyond to help the team close that big deal!", "JJ"),
            Announcement: new("Q2 Town Hall Meeting", "Join us on May 25, 2024 at 10:00 AM IST", "Company", "2 days ago"),
            UpcomingEvent: new("Q2 Town Hall Meeting", "MAY 25", "May 25, 2024 · 10:00 AM - 11:00 AM", "Join")
        );
    }
}
