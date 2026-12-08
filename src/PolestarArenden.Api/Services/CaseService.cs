using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Services;

public class CaseService(AppDbContext db) : ICaseService
{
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

        var workshopName = await db.Workshops
            .Where(w => w.Id == workshopId)
            .Select(w => w.Name)
            .SingleAsync();

        return ToDto(newCase, workshopName);
    }

    private static CaseDto ToDto(Case c, string workshopName) => new(
        c.Id, c.Status, workshopName, c.Vin, c.CarModel, c.Mileage, c.FaultType,
        c.FaultDescription, c.EstimatedCost, c.ProposedType, c.CarAtWorkshop,
        c.CreatedAt, c.SubmittedAt);
}