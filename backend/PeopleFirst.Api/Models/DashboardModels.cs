namespace PeopleFirst.Api.Models;

public sealed record Metric(string Label, string Value, string Change, string Icon, string Tone);
public sealed record Okr(string Title, string Subtitle, int Progress, string Status, string Tone, string Icon);
public sealed record FeedbackSummary(string Label, int Count, int Percentage, string Tone);
public sealed record Feedback(string Author, string Team, string Initials, string Message, string TimeAgo);
public sealed record Badge(string Name, string Icon, string Tone);
public sealed record Recognition(string Employee, string Team, string RecognizedBy, string TimeAgo, string Message, string Avatar);
public sealed record Announcement(string Title, string Description, string Tag, string TimeAgo);
public sealed record EventItem(string Title, string Date, string Time, string Action);

public sealed record DashboardResponse(
    IReadOnlyList<Metric> Metrics,
    IReadOnlyList<Okr> Okrs,
    string FeedbackScore,
    string FeedbackChange,
    IReadOnlyList<FeedbackSummary> FeedbackSummary,
    Feedback RecentFeedback,
    IReadOnlyList<Badge> Badges,
    int BadgesThisMonth,
    Recognition Recognition,
    Announcement Announcement,
    EventItem UpcomingEvent);
