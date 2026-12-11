using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Errors;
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

    // Samma fält används när ett ärende skapas och när det ändras.
    // I ett utkast kan fält saknas (US-1.3). En tom text sparas som "" och ett tomt tal som null.
    private static void CopyFields(CreateCaseRequest request, Case target)
    {
        target.Vin = request.Vin?.Trim().ToUpperInvariant() ?? string.Empty;
        target.CarModel = request.CarModel.Trim();
        target.Mileage = request.Mileage;
        target.FaultType = request.FaultType.Trim();
        target.FaultDescription = request.FaultDescription?.Trim() ?? string.Empty;
        target.EstimatedCost = request.EstimatedCost;
        target.ProposedType = request.ProposedType;
        target.CarAtWorkshop = request.CarAtWorkshop;
    }

    // MB-1: en annan verkstads ärende ger samma svar som ett ärende som inte finns.
    private async Task<Case> FindOwnCaseAsync(int id, int workshopId)
    {
        return await db.Cases.SingleOrDefaultAsync(c => c.Id == id && c.WorkshopId == workshopId)
            ?? throw new NotFoundException("Ärendet finns inte.");
    }

    public async Task<CaseDto> CreateAsync(CreateCaseRequest request, int userId, int workshopId)
    {
        var now = DateTime.UtcNow;
        var status = request.Submit ? CaseStatus.Submitted : CaseStatus.Draft;

        var newCase = new Case
        {
            WorkshopId = workshopId,
            CreatedById = userId,
            Status = status,
            CreatedAt = now,
            SubmittedAt = request.Submit ? now : null,
        };
        CopyFields(request, newCase);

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

    public async Task<CaseDto> UpdateAsync(int id, CreateCaseRequest request, int userId, int workshopId)
    {
        var theCase = await FindOwnCaseAsync(id, workshopId);

        // MB-3: ett inskickat eller beslutat ärende får inte ändras.
        if (theCase.Status != CaseStatus.Draft && theCase.Status != CaseStatus.NeedsInfo)
            throw new ForbiddenException("Ärendet är inskickat och kan inte ändras.");

        CopyFields(request, theCase);

        if (request.Submit)
        {
            var now = DateTime.UtcNow;
            db.CaseEvents.Add(new CaseEvent
            {
                CaseId = theCase.Id,
                UserId = userId,
                FromStatus = theCase.Status,
                ToStatus = CaseStatus.Submitted,
                CreatedAt = now,
            });

            theCase.Status = CaseStatus.Submitted;

            // Beslutstiden räknas från första gången ärendet skickades in.
            theCase.SubmittedAt ??= now;
        }

        await db.SaveChangesAsync();

        return await db.Cases.Where(c => c.Id == id).Select(AsDto).SingleAsync();
    }

    public async Task DeleteAsync(int id, int workshopId)
    {
        var theCase = await FindOwnCaseAsync(id, workshopId);

        // MB-3: bara utkast får tas bort. Ett inskickat ärende finns kvar.
        if (theCase.Status != CaseStatus.Draft)
            throw new ForbiddenException("Bara utkast kan tas bort.");

        db.Cases.Remove(theCase);
        await db.SaveChangesAsync();
    }

    public async Task<RequestInfoResponse> RequestInfoAsync(int id, RequestInfoRequest request, int handlerId)
    {
        // Handläggare ser inte utkast, så ett utkast räknas som att ärendet inte finns.
        var theCase = await db.Cases.SingleOrDefaultAsync(c => c.Id == id && c.Status != CaseStatus.Draft)
            ?? throw new NotFoundException("Ärendet finns inte.");

        if (theCase.Status != CaseStatus.Submitted)
            throw new ConflictException("Det går bara att begära mer information om ett inskickat ärende.");

        // Texten sparas i historiken. Verkstaden ser den när den öppnar ärendet (US-1.4).
        db.CaseEvents.Add(new CaseEvent
        {
            CaseId = theCase.Id,
            UserId = handlerId,
            FromStatus = theCase.Status,
            ToStatus = CaseStatus.NeedsInfo,
            Note = request.Message.Trim(),
            CreatedAt = DateTime.UtcNow,
        });

        theCase.Status = CaseStatus.NeedsInfo;
        await db.SaveChangesAsync();

        return new RequestInfoResponse(theCase.Id, theCase.Status);
    }
}