using System.ComponentModel.DataAnnotations;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Dtos;

// Ett utkast får sparas fast fält saknas (US-1.3). När ärendet skickas in måste allt vara ifyllt.
// Därför kontrolleras chassinummer, mätarställning, felbeskrivning och kostnad i Validate i stället för
// med [Required]. Formatet kontrolleras alltid när ett fält är ifyllt.
public class CreateCaseRequest : IValidatableObject
{
    // 17 tecken: bokstäver utom I, O och Q, och siffror.
    [RegularExpression("^[A-HJ-NPR-Za-hj-npr-z0-9]{17}$",
        ErrorMessage = "Chassinumret ska ha 17 tecken: bokstäver (utom I, O och Q) och siffror.")]
    public string? Vin { get; set; }

    [Required(ErrorMessage = "Bilmodell krävs.")]
    [MaxLength(50)]
    public string CarModel { get; set; } = string.Empty;

    [Range(0, 2_000_000, ErrorMessage = "Mätarställningen ska vara mellan 0 och 2 000 000 km.")]
    public int? Mileage { get; set; }

    [Required(ErrorMessage = "Feltyp krävs.")]
    [MaxLength(50)]
    public string FaultType { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? FaultDescription { get; set; }

    [Range(typeof(decimal), "1", "10000000", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Kostnaden ska vara mellan 1 och 10 000 000 kr.")]
    public decimal? EstimatedCost { get; set; }

    [Required(ErrorMessage = "Typ krävs.")]
    [AllowedValues(CaseTypes.Warranty, CaseTypes.Goodwill, ErrorMessage = "Typ ska vara Warranty eller Goodwill.")]
    public string ProposedType { get; set; } = string.Empty;

    public bool CarAtWorkshop { get; set; }

    // true = "Skicka in", false = "Spara utkast"
    public bool Submit { get; set; } = true;

    // Körs efter attributen ovan. Ett utkast behöver inte ha alla fält ifyllda.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Submit)
            yield break;

        if (string.IsNullOrWhiteSpace(Vin))
            yield return new ValidationResult("Chassinummer krävs.", new[] { nameof(Vin) });

        if (Mileage is null)
            yield return new ValidationResult("Mätarställning krävs.", new[] { nameof(Mileage) });

        if (string.IsNullOrWhiteSpace(FaultDescription))
            yield return new ValidationResult("Felbeskrivning krävs.", new[] { nameof(FaultDescription) });

        if (EstimatedCost is null)
            yield return new ValidationResult("Uppskattad kostnad krävs.", new[] { nameof(EstimatedCost) });
    }
}

public record CaseDto(
    int Id,
    string Status,
    string WorkshopName,
    string Vin,
    string CarModel,
    int? Mileage,
    string FaultType,
    string FaultDescription,
    decimal? EstimatedCost,
    string ProposedType,
    bool CarAtWorkshop,
    DateTime CreatedAt,
    DateTime? SubmittedAt);


public record CaseEventDto(string? FromStatus, string ToStatus, string UserName, string? Note, DateTime CreatedAt);

public record CaseDetailsDto(CaseDto Case, IReadOnlyList<CaseEventDto> History, IReadOnlyList<DecisionDto> Decisions);

// Handläggaren skriver vad som saknas (US-2.3).
public class RequestInfoRequest
{
    [Required(ErrorMessage = "Skriv vad som saknas.")]
    [MaxLength(2000, ErrorMessage = "Texten får vara högst 2000 tecken.")]
    public string Message { get; set; } = string.Empty;
}

public record RequestInfoResponse(int CaseId, string Status);