using GamingBlog.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GamingBlog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DashboardController(IGamingCatalogService catalog) : ControllerBase
{
    /// <summary>All data needed to paint the dashboard in one request.</summary>
    [HttpGet("summary")]
    public IActionResult GetSummary() => Ok(catalog.GetDashboard());

    [HttpGet("stats")]
    public IActionResult GetStats() => Ok(catalog.GetDashboard().Stats);

    [HttpGet("activity")]
    public IActionResult GetActivity() => Ok(catalog.GetDashboard().Activities);

    [HttpGet("leaderboard")]
    public IActionResult GetLeaderboard() => Ok(catalog.GetDashboard().Leaderboard);

    [HttpGet("weekly-activity")]
    public IActionResult GetWeeklyActivity() => Ok(catalog.GetDashboard().WeeklyActivity);
}
