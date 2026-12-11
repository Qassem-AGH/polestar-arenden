using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Services;

public class StatsService(AppDbContext db) : IStatsService
{
    // Målet från kunden: beslut inom två arbetsdagar.
    public const double TargetWorkingDays = 2;

    // En rad i historiken: vilken status ärendet fick och när.
    public record StatusChange(string ToStatus, DateTime At);

    public async Task<StatsDto> GetAsync()
    {
        // Ärenden som väntar på teamledaren räknas inte än, eftersom verkstaden inte har fått sitt svar.
        var cases = await db.Cases
            .Where(c => c.Status == CaseStatus.Decided && c.SubmittedAt != null)
            .Select(c => new
            {
                SubmittedAt = c.SubmittedAt!.Value,
                Changes = c.Events
                    .OrderBy(e => e.CreatedAt).ThenBy(e => e.Id)
                    .Select(e => new StatusChange(e.ToStatus, e.CreatedAt))
                    .ToList(),
            })
            .ToListAsync();

        var times = cases
            .Select(c => DecisionTime(c.SubmittedAt, c.Changes))
            .Where(t => t != null)
            .Select(t => t!.Value)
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

    // Beslutstiden i arbetsdagar: från att ärendet skickades in till att det fick status "Beslutat".
    // Tiden då ärendet låg hos verkstaden med status "Behöver mer information" räknas inte (US-2.3).
    // Null om ärendet aldrig fick status "Beslutat".
    public static double? DecisionTime(DateTime submittedAt, IReadOnlyList<StatusChange> changes)
    {
        var decided = changes.LastOrDefault(c => c.ToStatus == CaseStatus.Decided);
        if (decided is null)
            return null;

        var days = WorkingDays.Between(submittedAt, decided.At);

        for (var i = 0; i < changes.Count; i++)
        {
            if (changes[i].ToStatus != CaseStatus.NeedsInfo)
                continue;

            // Tiden hos verkstaden slutar när ärendet byter status igen, oftast när verkstaden skickar in.
            var end = i + 1 < changes.Count ? changes[i + 1].At : decided.At;
            days -= WorkingDays.Between(changes[i].At, end);
        }

        return Math.Max(days, 0);
    }
}