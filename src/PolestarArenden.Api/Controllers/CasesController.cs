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
public class CasesController(ICaseService caseService) : ControllerBase
{
    // POST /api/cases – bara verkstadsrådgivare får skapa ärenden (UC-1)
    [HttpPost]
    [Authorize(Roles = Roles.WorkshopAdvisor)]
    public async Task<ActionResult<CaseDto>> Create(CreateCaseRequest request)
    {
        var workshopId = User.GetWorkshopId();
        if (workshopId is null)
            return Forbid();

        var created = await caseService.CreateAsync(request, User.GetUserId(), workshopId.Value);
        return Created($"/api/cases/{created.Id}", created);
    }
}