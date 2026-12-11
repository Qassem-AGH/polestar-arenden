namespace PolestarArenden.Api.Models;

public class Case
{
    // Id är ärendenumret, till exempel 1001.
    public int Id { get; set; }

    public int WorkshopId { get; set; }
    public Workshop? Workshop { get; set; }

    public int CreatedById { get; set; }
    public User? CreatedBy { get; set; }

    public string Vin { get; set; } = string.Empty;
    public string CarModel { get; set; } = string.Empty;
    // Mätarställning och kostnad är null i ett utkast där de inte är ifyllda (US-1.3).
    public int? Mileage { get; set; }
    public string FaultType { get; set; } = string.Empty;
    public string FaultDescription { get; set; } = string.Empty;
    public decimal? EstimatedCost { get; set; }
    public string ProposedType { get; set; } = string.Empty;
    public string? DecidedType { get; set; }
    public bool CarAtWorkshop { get; set; }

    public string Status { get; set; } = CaseStatus.Draft;
    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }

    public List<CaseEvent> Events { get; set; } = [];
    public List<Decision> Decisions { get; set; } = [];
}