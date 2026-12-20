using GamingBlog.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GamingBlog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TournamentsController(IGamingCatalogService catalog) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(catalog.GetTournaments());
}
