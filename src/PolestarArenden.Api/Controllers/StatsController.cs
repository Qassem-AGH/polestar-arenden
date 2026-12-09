using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.Api.Controllers;

[ApiController]
[Route("api/stats")]
[Authorize(Roles = Roles.TeamLeader)]
public class StatsController(IStatsService statsService) : ControllerBase
{
    // GET /api/stats – beslutstider för teamledaren (US-3.1)
    [HttpGet]
    public async Task<ActionResult<StatsDto>> Get()
    {
        var stats = await statsService.GetAsync();
        return Ok(stats);
    }
}