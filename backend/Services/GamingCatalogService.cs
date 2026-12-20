using GamingBlog.Api.Data;
using GamingBlog.Api.Models;

namespace GamingBlog.Api.Services;

public interface IGamingCatalogService
{
    DashboardSummary GetDashboard();
    IReadOnlyList<Game> GetGames(string? genre = null, string? search = null);
    Game? GetGame(int id);
    IReadOnlyList<string> GetGenres();
    IReadOnlyList<Tournament> GetTournaments();
    IReadOnlyList<CheatGame> GetCheatGames();
    CheatGame? GetCheatGame(int id);
    IReadOnlyList<CheatGameSummary> SearchCheatGames(string? search, int limit = 6);
}

/// <summary>In-memory implementation. Replace with a repository backed by EF Core when needed.</summary>
public sealed class GamingCatalogService : IGamingCatalogService
{
    public DashboardSummary GetDashboard() => new(
        Stats: GamingCatalog.Stats,
        ContinuePlaying: GamingCatalog.Games.Where(g => g.Status == "Playing").Take(4).ToList(),
        FeaturedGames: GamingCatalog.Games.Where(g => g.IsFeatured).ToList(),
        Activities: GamingCatalog.Activities,
        Leaderboard: GamingCatalog.Leaderboard,
        Tournaments: GamingCatalog.Tournaments,
        WeeklyActivity: GamingCatalog.WeeklyActivity);

    public IReadOnlyList<Game> GetGames(string? genre = null, string? search = null)
    {
        IEnumerable<Game> query = GamingCatalog.Games;

        if (!string.IsNullOrWhiteSpace(genre) &&
            !genre.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(g => g.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(g =>
                g.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                g.Genre.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                g.Developer.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query.ToList();
    }

    public Game? GetGame(int id) => GamingCatalog.Games.FirstOrDefault(g => g.Id == id);

    public IReadOnlyList<string> GetGenres() =>
        ["All", .. GamingCatalog.Games.Select(g => g.Genre).Distinct().OrderBy(g => g)];

    public IReadOnlyList<Tournament> GetTournaments() => GamingCatalog.Tournaments;

    public IReadOnlyList<CheatGame> GetCheatGames()
    {
        var sequences = CheatSequenceStore.Load();

        return CheatCatalog.Games
            .Select(g => sequences.TryGetValue(g.Id, out var sequence)
                ? g with { Sequence = sequence }
                : g)
            .OrderByDescending(g => g.Sequence)
            .ToList();
    }

    public CheatGame? GetCheatGame(int id) =>
        CheatCatalog.Games.FirstOrDefault(g => g.Id == id);

    public IReadOnlyList<CheatGameSummary> SearchCheatGames(string? search, int limit = 6)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return [];
        }

        var term = search.Trim();

        return GetCheatGames()
            .Where(g =>
                g.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                g.ShortTitle.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                g.Genre.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Take(Math.Clamp(limit, 1, 20))
            .Select(g => new CheatGameSummary(
                g.Id, g.Title, g.ShortTitle, g.Genre, g.Icon,
                g.CoverGradient, g.Accent, g.Platform, g.CheatCount)
            {
                Sequence = g.Sequence
            })
            .ToList();
    }
}
