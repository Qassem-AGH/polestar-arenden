using System.ComponentModel.DataAnnotations;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Dtos;

public class DecisionRequest
{
    [Required(ErrorMessage = "Beslut krävs.")]
    [AllowedValues(DecisionOutcomes.Approved, DecisionOutcomes.PartiallyApproved, DecisionOutcomes.Rejected,
        ErrorMessage = "Beslut ska vara Approved, PartiallyApproved eller Rejected.")]
    public string Outcome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Typ krävs.")]
    [AllowedValues(CaseTypes.Warranty, CaseTypes.Goodwill, ErrorMessage = "Typ ska vara Warranty eller Goodwill.")]
    public string Type { get; set; } = string.Empty;

    // Används bara vid "Delvis godkänt". Vid "Godkänt" betalar Polestar hela den uppskattade kostnaden.
    [Range(typeof(decimal), "1", "10000000", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Beloppet ska vara mellan 1 och 10 000 000 kr.")]
    public decimal? ApprovedAmount { get; set; }

    [Required(ErrorMessage = "Motivering krävs.")]
    [MaxLength(2000)]
    public string Motivation { get; set; } = string.Empty;
}

public record DecisionDto(
    int Id,
    string Outcome,
    string Type,
    decimal ApprovedAmount,
    string Motivation,
    string HandlerName,
    DateTime DecidedAt);

public record DecisionResponse(int CaseId, string Status, DecisionDto Decision);