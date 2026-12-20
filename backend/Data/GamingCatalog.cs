using GamingBlog.Api.Models;

namespace GamingBlog.Api.Data;

/// <summary>
/// In-memory seed data. Swap this for Entity Framework Core / a real database later;
/// the controllers and Angular client only depend on the service abstraction.
/// </summary>
public static class GamingCatalog
{
    public static readonly IReadOnlyList<Game> Games =
    [
        new Game(1, "Neon Drift", "Racing", "Velocity Labs",
            "linear-gradient(135deg, #c4b5fd 0%, #f9a8d4 100%)", "🏎️", 4.9, 86, 72,
            "Playing", "violet", true),
        new Game(2, "Starbound Odyssey", "Adventure", "Nova Interactive",
            "linear-gradient(135deg, #a5d8ff 0%, #b197fc 100%)", "🚀", 4.8, 124, 45,
            "Playing", "blue", true),
        new Game(3, "Shadow Realm", "RPG", "Darkforge Studios",
            "linear-gradient(135deg, #ffd8a8 0%, #faa7c7 100%)", "🗡️", 4.7, 212, 100,
            "Completed", "peach", true),
        new Game(4, "Pixel Pulse", "Indie", "BitBloom",
            "linear-gradient(135deg, #b2f2bb 0%, #a5d8ff 100%)", "👾", 4.6, 38, 28,
            "Playing", "mint", true),
        new Game(5, "Turbo Arena", "Action", "Redline Games",
            "linear-gradient(135deg, #ffa8a8 0%, #ffd43b 100%)", "💥", 4.5, 64, 60,
            "Playing", "coral", false),
        new Game(6, "Mystic Grove", "Puzzle", "Willow Softworks",
            "linear-gradient(135deg, #c0eb75 0%, #8ce99a 100%)", "🌿", 4.4, 19, 15,
            "New", "mint", false),
        new Game(7, "Galaxy Squad", "Shooter", "Orbit Entertainment",
            "linear-gradient(135deg, #91a7ff 0%, #e599f7 100%)", "🛸", 4.3, 147, 88,
            "Completed", "violet", false),
        new Game(8, "Court Legends", "Sports", "Slam Dunk Digital",
            "linear-gradient(135deg, #ffc078 0%, #ffa8a8 100%)", "🏀", 4.2, 52, 34,
            "Playing", "peach", false)
    ];

    public static readonly IReadOnlyList<Stat> Stats =
    [
        new Stat("games", "Total Games", "48", "+4 this month", "bi-grid-1x2-fill", "violet", "Your collection"),
        new Stat("hours", "Hours Played", "1,284", "+12.5%", "bi-clock-history", "mint", "All time"),
        new Stat("achievements", "Achievements", "326", "+18 this week", "bi-trophy-fill", "peach", "Unlocked badges"),
        new Stat("friends", "Friends Online", "24", "+6 right now", "bi-people-fill", "blue", "In your squad")
    ];

    public static readonly IReadOnlyList<Activity> Activities =
    [
        new Activity(1, "Maya Chen", "MC", "just unlocked", "Drift Master", "2 min ago", "violet"),
        new Activity(2, "Leo Park", "LP", "started playing", "Starbound Odyssey", "18 min ago", "blue"),
        new Activity(3, "Nina Fox", "NF", "reached level 50 in", "Shadow Realm", "1 hr ago", "peach"),
        new Activity(4, "Owen Reed", "OR", "added to their wishlist", "Pixel Pulse", "3 hrs ago", "mint")
    ];

    public static readonly IReadOnlyList<LeaderboardEntry> Leaderboard =
    [
        new LeaderboardEntry(1, "Maya Chen", "MC", 24850, "violet", "up"),
        new LeaderboardEntry(2, "Leo Park", "LP", 23120, "blue", "up"),
        new LeaderboardEntry(3, "Alex Rivera", "AR", 22480, "peach", "up"),
        new LeaderboardEntry(4, "Nina Fox", "NF", 21090, "mint", "down"),
        new LeaderboardEntry(5, "Owen Reed", "OR", 19760, "violet", "up")
    ];

    public static readonly IReadOnlyList<Tournament> Tournaments =
    [
        new Tournament(1, "Neon Cup Qualifier", "Neon Drift", "Nov 22, 6:00 PM", "$2,500", 128, "violet"),
        new Tournament(2, "Galaxy Showdown", "Galaxy Squad", "Nov 25, 8:00 PM", "$1,800", 64, "blue"),
        new Tournament(3, "Pixel Sprint", "Pixel Pulse", "Nov 28, 4:00 PM", "$900", 32, "mint")
    ];

    public static readonly IReadOnlyList<WeeklyActivity> WeeklyActivity =
    [
        new WeeklyActivity("Mon", 3),
        new WeeklyActivity("Tue", 5),
        new WeeklyActivity("Wed", 2),
        new WeeklyActivity("Thu", 6),
        new WeeklyActivity("Fri", 4),
        new WeeklyActivity("Sat", 7),
        new WeeklyActivity("Sun", 5)
    ];
}
