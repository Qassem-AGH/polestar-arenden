using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Errors;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Services;

public class TeamLeaderService(AppDbContext db) : ITeamLeaderService
{
    public async Task<IReadOnlyList<PendingApprovalDto>> GetPendingAsync()
    {
        // Det senaste beslutet (högst Id) i varje ärende som väntar på teamledaren. Äldst först.
        return await db.Decisions
            .Where(d => d.Case!.Status == CaseStatus.AwaitingTeamLeader
                     && d.Id == d.Case!.Decisions.Max(x => x.Id))
            .OrderBy(d => d.DecidedAt)
            .Select(d => new PendingApprovalDto(d.CaseId, d.Case!.Workshop!.Name, d.Case!.CarModel,
                d.Outcome, d.Type, d.ApprovedAmount, d.Handler!.Name, d.DecidedAt))
            .ToListAsync();
    }

    public async Task<TeamLeaderApprovalResponse> ReviewAsync(int caseId, TeamLeaderApprovalRequest request, int teamLeaderId)
    {
        // Teamledaren ser inte utkast, så ett utkast räknas som att ärendet inte finns.
        var theCase = await db.Cases.SingleOrDefaultAsync(c => c.Id == caseId && c.Status != CaseStatus.Draft)
            ?? throw new NotFoundException("Ärendet finns inte.");

        if (theCase.Status != CaseStatus.AwaitingTeamLeader)
            throw new ConflictException("Ärendet väntar inte på teamledaren.");

        var comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim();

        if (request.Action == TeamLeaderActions.SendBack && comment is null)
            throw new BusinessRuleException("Comment", "Skriv en kommentar när du skickar tillbaka beslutet.");

        // Det senaste beslutet är det som väntar på godkännande.
        var decision = await db.Decisions
            .Where(d => d.CaseId == caseId)
            .OrderByDescending(d => d.Id)
            .FirstAsync();

        var now = DateTime.UtcNow;
        var oldStatus = theCase.Status;

        if (request.Action == TeamLeaderActions.Approve)
        {
            decision.TeamLeaderId = teamLeaderId;
            decision.TeamLeaderApprovedAt = now;
            theCase.Status = CaseStatus.Decided;
        }
        else
        {
            // Beslutet tas inte bort. Ärendet går tillbaka till kön och handläggaren fattar ett nytt beslut.
            theCase.Status = CaseStatus.Submitted;
        }

        // Historiken visar teamledarens namn, tiden och kommentaren.
        db.CaseEvents.Add(new CaseEvent
        {
            CaseId = theCase.Id,
            UserId = teamLeaderId,
            FromStatus = oldStatus,
            ToStatus = theCase.Status,
            Note = comment,
            CreatedAt = now,
        });

        await db.SaveChangesAsync();

        return new TeamLeaderApprovalResponse(theCase.Id, theCase.Status);
    }
}