using GamingBlog.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GamingBlog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class GamesController(IGamingCatalogService catalog) : ControllerBase
{
    /// <summary>GET /api/games?genre=Racing&amp;search=neon</summary>
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? genre, [FromQuery] string? search) =>
        Ok(catalog.GetGames(genre, search));

    [HttpGet("genres")]
    public IActionResult GetGenres() => Ok(catalog.GetGenres());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var game = catalog.GetGame(id);
        return game is null ? NotFound(new { message = $"Game {id} was not found." }) : Ok(game);
    }
}
