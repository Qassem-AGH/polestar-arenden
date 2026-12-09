using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.Api.Controllers;

[ApiController]
[Route("api/teamleader")]
[Authorize(Roles = Roles.TeamLeader)]
public class TeamLeaderController(ITeamLeaderService teamLeaderService) : ControllerBase
{
    // GET /api/teamleader/pending – beslut över 20 000 kr som väntar på teamledaren (US-3.2)
    [HttpGet("pending")]
    public async Task<ActionResult<IReadOnlyList<PendingApprovalDto>>> GetPending()
    {
        var pending = await teamLeaderService.GetPendingAsync();
        return Ok(pending);
    }
}