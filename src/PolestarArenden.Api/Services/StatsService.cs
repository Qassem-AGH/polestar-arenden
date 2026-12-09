using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Services;

public class StatsService(AppDbContext db) : IStatsService
{
    // Målet från kunden: beslut inom två arbetsdagar.
    public const double TargetWorkingDays = 2;

    public async Task<StatsDto> GetAsync()
    {
        // Beslutstiden räknas från att ärendet skickades in till att det fick status "Beslutat".
        // Ärenden som väntar på teamledaren räknas inte än, eftersom verkstaden inte har fått sitt svar.
        var cases = await db.Cases
            .Where(c => c.Status == CaseStatus.Decided && c.SubmittedAt != null)
            .Select(c => new
            {
                SubmittedAt = c.SubmittedAt!.Value,
                DecidedAt = c.Events
                    .Where(e => e.ToStatus == CaseStatus.Decided)
                    .Max(e => (DateTime?)e.CreatedAt),
            })
            .ToListAsync();

        var times = cases
            .Where(c => c.DecidedAt != null)
            .Select(c => WorkingDays.Between(c.SubmittedAt, c.DecidedAt!.Value))
            .ToList();

        if (times.Count == 0)
            return new StatsDto(0, null, 0, null);

        var withinTarget = times.Count(t => t <= TargetWorkingDays);

        return new StatsDto(
            times.Count,
            Math.Round(times.Average(), 1),
            withinTarget,
            (int)Math.Round(100.0 * withinTarget / times.Count));
    }
}