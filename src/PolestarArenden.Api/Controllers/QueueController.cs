using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.Api.Controllers;

[ApiController]
[Route("api/queue")]
[Authorize(Roles = $"{Roles.Handler},{Roles.TeamLeader}")]
public class QueueController(ICaseService caseService) : ControllerBase
{
    // GET /api/queue – kön för handläggare och teamledare (US-2.1)
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CaseDto>>> Get()
    {
        var queue = await caseService.GetQueueAsync();
        return Ok(queue);
    }
}