namespace GamingBlog.Api.Models;

/// <summary>A game shown in the library, featured strip and continue-playing list.</summary>
public sealed record Game(
    int Id,
    string Title,
    string Genre,
    string Developer,
    string CoverGradient,
    string Icon,
    double Rating,
    int HoursPlayed,
    int Progress,
    string Status,
    string Accent,
    bool IsFeatured);

/// <summary>A metric displayed in the dashboard stat cards.</summary>
public sealed record Stat(
    string Id,
    string Label,
    string Value,
    string Change,
    string Icon,
    string Tone,
    string Hint);

/// <summary>An item in the friends/community activity feed.</summary>
public sealed record Activity(
    int Id,
    string User,
    string Initials,
    string Action,
    string Game,
    string Time,
    string Tone);

/// <summary>A row on the leaderboard.</summary>
public sealed record LeaderboardEntry(
    int Rank,
    string Player,
    string Initials,
    int Points,
    string Tone,
    string Trend);

/// <summary>An upcoming tournament card.</summary>
public sealed record Tournament(
    int Id,
    string Name,
    string Game,
    string Date,
    string Prize,
    int Participants,
    string Tone);

/// <summary>One day of play-time used by the weekly chart.</summary>
public sealed record WeeklyActivity(string Day, int Hours);

/// <summary>Everything the dashboard needs in a single payload.</summary>
public sealed record DashboardSummary(
    IReadOnlyList<Stat> Stats,
    IReadOnlyList<Game> ContinuePlaying,
    IReadOnlyList<Game> FeaturedGames,
    IReadOnlyList<Activity> Activities,
    IReadOnlyList<LeaderboardEntry> Leaderboard,
    IReadOnlyList<Tournament> Tournaments,
    IReadOnlyList<WeeklyActivity> WeeklyActivity);
