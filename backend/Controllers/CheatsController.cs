using GamingBlog.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GamingBlog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CheatsController(IGamingCatalogService catalog) : ControllerBase
{
    /// <summary>The eight game thumbnails for the Popular Cheat Code page.</summary>
    [HttpGet("games")]
    public IActionResult GetGames() => Ok(catalog.GetCheatGames());

    /// <summary>Full cheat list for one game (id 1 = GTA San Andreas).</summary>
    [HttpGet("games/{id:int}")]
    public IActionResult GetGame(int id)
    {
        var game = catalog.GetCheatGame(id);
        return game is null ? NotFound(new { message = $"Cheat list {id} was not found." }) : Ok(game);
    }

    /// <summary>Autocomplete suggestions for the Popular Cheat Code search bar.</summary>
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? q = null, [FromQuery] int limit = 6) =>
        Ok(catalog.SearchCheatGames(q, limit));

    /// <summary>Shortcut to the highest-sequence (latest) game's cheats.</summary>
    [HttpGet("popular")]
    public IActionResult GetPopular() => Ok(catalog.GetCheatGames().FirstOrDefault());
}
