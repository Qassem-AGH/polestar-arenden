using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Extensions;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.Api.Controllers;

[ApiController]
[Route("api/cases")]
[Authorize]
public class CasesController(
    ICaseService caseService,
    IDecisionService decisionService,
    ITeamLeaderService teamLeaderService) : ControllerBase
{
    // GET /api/cases – verkstaden ser sina egna ärenden, Polestar ser alla inskickade (US-1.2)
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CaseDto>>> GetAll()
    {
        var cases = await caseService.GetListAsync(User.ToCurrentUser());
        return Ok(cases);
    }

    // GET /api/cases/1001 – ett ärende med historik och beslut
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CaseDetailsDto>> GetById(int id)
    {
        var details = await caseService.GetByIdAsync(id, User.ToCurrentUser());

        // Samma svar om ärendet inte finns och om det tillhör en annan verkstad (MB-1).
        if (details is null)
            return Problem(title: "Ärendet finns inte.", statusCode: StatusCodes.Status404NotFound);

        return Ok(details);
    }

    // POST /api/cases – bara verkstadsrådgivare får skapa ärenden (UC-1)
    [HttpPost]
    [Authorize(Roles = Roles.WorkshopAdvisor)]
    public async Task<ActionResult<CaseDto>> Create(CreateCaseRequest request)
    {
        var workshopId = User.GetWorkshopId();
        if (workshopId is null)
            return Forbid();

        var created = await caseService.CreateAsync(request, User.GetUserId(), workshopId.Value);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/cases/1001 – ändra ett utkast eller komplettera ett ärende (US-1.4, MB-3)
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.WorkshopAdvisor)]
    public async Task<ActionResult<CaseDto>> Update(int id, CreateCaseRequest request)
    {
        var workshopId = User.GetWorkshopId();
        if (workshopId is null)
            return Forbid();

        var updated = await caseService.UpdateAsync(id, request, User.GetUserId(), workshopId.Value);
        return Ok(updated);
    }

    // DELETE /api/cases/1001 – bara utkast får tas bort (MB-3)
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.WorkshopAdvisor)]
    public async Task<IActionResult> Delete(int id)
    {
        var workshopId = User.GetWorkshopId();
        if (workshopId is null)
            return Forbid();

        await caseService.DeleteAsync(id, workshopId.Value);
        return NoContent();
    }

    // POST /api/cases/1001/decision – bara handläggare får besluta (US-2.2, MB-2, MB-4)
    [HttpPost("{id:int}/decision")]
    [Authorize(Roles = Roles.Handler)]
    public async Task<ActionResult<DecisionResponse>> Decide(int id, DecisionRequest request)
    {
        var result = await decisionService.DecideAsync(id, request, User.GetUserId());
        return Ok(result);
    }

    // POST /api/cases/1001/request-info – handläggaren ber verkstaden om mer information (US-2.3)
    [HttpPost("{id:int}/request-info")]
    [Authorize(Roles = Roles.Handler)]
    public async Task<ActionResult<RequestInfoResponse>> RequestInfo(int id, RequestInfoRequest request)
    {
        var result = await caseService.RequestInfoAsync(id, request, User.GetUserId());
        return Ok(result);
    }

    // POST /api/cases/1001/teamleader-approval – teamledaren godkänner eller skickar tillbaka (US-3.2)
    [HttpPost("{id:int}/teamleader-approval")]
    [Authorize(Roles = Roles.TeamLeader)]
    public async Task<ActionResult<TeamLeaderApprovalResponse>> ReviewDecision(int id, TeamLeaderApprovalRequest request)
    {
        var result = await teamLeaderService.ReviewAsync(id, request, User.GetUserId());
        return Ok(result);
    }
}