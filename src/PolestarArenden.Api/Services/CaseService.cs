using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Services;

public class CaseService(AppDbContext db) : ICaseService
{
    // Samma omvandling från Case till CaseDto överallt. EF Core gör om den till SQL.
    private static readonly Expression<Func<Case, CaseDto>> AsDto = c => new CaseDto(
        c.Id, c.Status, c.Workshop!.Name, c.Vin, c.CarModel, c.Mileage, c.FaultType,
        c.FaultDescription, c.EstimatedCost, c.ProposedType, c.CarAtWorkshop,
        c.CreatedAt, c.SubmittedAt);

    // Behörighet för data: verkstaden ser bara sina egna ärenden (även utkast),
    // Polestar ser alla ärenden utom utkast.
    private IQueryable<Case> VisibleCases(CurrentUser user)
    {
        if (user.Role == Roles.WorkshopAdvisor)
            return db.Cases.Where(c => c.WorkshopId == user.WorkshopId);

        return db.Cases.Where(c => c.Status != CaseStatus.Draft);
    }

    public async Task<CaseDto> CreateAsync(CreateCaseRequest request, int userId, int workshopId)
    {
        var now = DateTime.UtcNow;
        var status = request.Submit ? CaseStatus.Submitted : CaseStatus.Draft;

        var newCase = new Case
        {
            WorkshopId = workshopId,
            CreatedById = userId,
            Vin = request.Vin.Trim().ToUpperInvariant(),
            CarModel = request.CarModel.Trim(),
            Mileage = request.Mileage!.Value,
            FaultType = request.FaultType.Trim(),
            FaultDescription = request.FaultDescription.Trim(),
            EstimatedCost = request.EstimatedCost!.Value,
            ProposedType = request.ProposedType,
            CarAtWorkshop = request.CarAtWorkshop,
            Status = status,
            CreatedAt = now,
            SubmittedAt = request.Submit ? now : null,
        };

        // Historiken börjar med att ärendet skapas.
        newCase.Events.Add(new CaseEvent
        {
            UserId = userId,
            FromStatus = null,
            ToStatus = status,
            CreatedAt = now,
        });

        db.Cases.Add(newCase);
        await db.SaveChangesAsync();

        return await db.Cases.Where(c => c.Id == newCase.Id).Select(AsDto).SingleAsync();
    }

    public async Task<IReadOnlyList<CaseDto>> GetListAsync(CurrentUser user)
    {
        return await VisibleCases(user)
            .OrderByDescending(c => c.CreatedAt)
            .Select(AsDto)
            .ToListAsync();
    }

    public async Task<CaseDetailsDto?> GetByIdAsync(int id, CurrentUser user)
    {
        var caseDto = await VisibleCases(user)
            .Where(c => c.Id == id)
            .Select(AsDto)
            .SingleOrDefaultAsync();

        if (caseDto is null)
            return null;

        var history = await db.CaseEvents
            .Where(e => e.CaseId == id)
            .OrderBy(e => e.CreatedAt).ThenBy(e => e.Id)
            .Select(e => new CaseEventDto(e.FromStatus, e.ToStatus, e.User!.Name, e.Note, e.CreatedAt))
            .ToListAsync();

        var decisions = await db.Decisions
    .Where(d => d.CaseId == id)
    .OrderBy(d => d.DecidedAt)
    .Select(d => new DecisionDto(d.Id, d.Outcome, d.Type, d.ApprovedAmount,
        d.Motivation, d.Handler!.Name, d.DecidedAt))
    .ToListAsync();

        return new CaseDetailsDto(caseDto, history, decisions);
    }


    public async Task<IReadOnlyList<CaseDto>> GetQueueAsync()
    {
        return await db.Cases
            .Where(c => c.Status == CaseStatus.Submitted)
            .OrderByDescending(c => c.CarAtWorkshop)
            .ThenBy(c => c.SubmittedAt)
            .Select(AsDto)
            .ToListAsync();
    }
}