using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Errors;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Services;

public class DecisionService(AppDbContext db) : IDecisionService
{
    // Belopp över gränsen måste godkännas av teamledaren (UC-3, 7a).
    public const decimal TeamLeaderLimit = 20_000m;

    public async Task<DecisionResponse> DecideAsync(int caseId, DecisionRequest request, int handlerId)
    {
        // Handläggare ser inte utkast, så ett utkast räknas som att ärendet inte finns.
        var theCase = await db.Cases.SingleOrDefaultAsync(c => c.Id == caseId && c.Status != CaseStatus.Draft)
            ?? throw new NotFoundException("Ärendet finns inte.");

        // MB-4: ett ärende som redan har ett beslut kan inte få ett nytt.
        if (theCase.Status != CaseStatus.Submitted)
            throw new ConflictException("Ärendet kan inte beslutas nu. Det har redan ett beslut eller väntar på något annat.");

        // Ett inskickat ärende har alltid en kostnad. Det kontrolleras när verkstaden skickar in det.
        var estimatedCost = theCase.EstimatedCost ?? 0m;

        var amount = request.Outcome switch
        {
            DecisionOutcomes.Approved => estimatedCost,
            DecisionOutcomes.Rejected => 0m,
            _ => request.ApprovedAmount
                 ?? throw new BusinessRuleException("ApprovedAmount", "Belopp krävs vid delvis godkänt."),
        };

        if (request.Outcome == DecisionOutcomes.PartiallyApproved && amount > estimatedCost)
            throw new BusinessRuleException("ApprovedAmount", "Beloppet får inte vara större än den uppskattade kostnaden.");

        var now = DateTime.UtcNow;
        var oldStatus = theCase.Status;
        var newStatus = amount > TeamLeaderLimit ? CaseStatus.AwaitingTeamLeader : CaseStatus.Decided;

        var decision = new Decision
        {
            CaseId = theCase.Id,
            HandlerId = handlerId,
            Outcome = request.Outcome,
            Type = request.Type,
            ApprovedAmount = amount,
            Motivation = request.Motivation.Trim(),
            DecidedAt = now,
        };
        db.Decisions.Add(decision);

        theCase.Status = newStatus;
        theCase.DecidedType = request.Type;

        // Historiken visar vem som beslutade och när.
        db.CaseEvents.Add(new CaseEvent
        {
            CaseId = theCase.Id,
            UserId = handlerId,
            FromStatus = oldStatus,
            ToStatus = newStatus,
            Note = $"{request.Outcome}, {amount:0} kr",
            CreatedAt = now,
        });

        await db.SaveChangesAsync();

        var handlerName = await db.Users.Where(u => u.Id == handlerId).Select(u => u.Name).SingleAsync();
        var decisionDto = new DecisionDto(decision.Id, decision.Outcome, decision.Type,
            decision.ApprovedAmount, decision.Motivation, handlerName, decision.DecidedAt);

        return new DecisionResponse(theCase.Id, newStatus, decisionDto);
    }
}