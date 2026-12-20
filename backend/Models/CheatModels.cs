namespace GamingBlog.Api.Models;

/// <summary>A single cheat code with its effect and the platform it applies to.</summary>
public sealed record CheatCode(int Id, string Category, string Code, string Description, string Platform = "PC");

/// <summary>A game tile shown in the Popular Cheat Code grid.</summary>
public sealed record CheatGameSummary(
    int Id,
    string Title,
    string ShortTitle,
    string Genre,
    string Icon,
    string CoverGradient,
    string Accent,
    string Platform,
    int CheatCount)
{
    /// <summary>Higher values appear first in the Popular Cheat Code grid.</summary>
    public int Sequence { get; init; } = Id;
}

/// <summary>A game tile plus its full cheat list.</summary>
public sealed record CheatGame(
    int Id,
    string Title,
    string ShortTitle,
    string Genre,
    string Icon,
    string CoverGradient,
    string Accent,
    string Platform,
    int CheatCount,
    IReadOnlyList<CheatCode> Cheats)
{
    /// <summary>Higher values appear first. Defaults to the game id.</summary>
    public int Sequence { get; init; } = Id;
}
