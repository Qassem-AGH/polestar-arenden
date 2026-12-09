namespace PolestarArenden.Api.Dtos;

// Svar från GET /api/stats (US-3.1).
// AverageWorkingDays och PercentWithinTarget är null när inga ärenden har beslutats.
public record StatsDto(
    int DecidedCount,
    double? AverageWorkingDays,
    int WithinTargetCount,
    int? PercentWithinTarget);