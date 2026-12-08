namespace PolestarArenden.Api.Models;

// Ett beslut tas aldrig bort eller ändras. Ett nytt beslut blir en ny rad (MB-4).
public class Decision
{
    public int Id { get; set; }

    public int CaseId { get; set; }
    public Case? Case { get; set; }

    public int HandlerId { get; set; }
    public User? Handler { get; set; }

    public string Outcome { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal ApprovedAmount { get; set; }
    public string Motivation { get; set; } = string.Empty;
    public DateTime DecidedAt { get; set; }

    // Fylls i när teamledaren godkänner ett belopp över 20 000 kr (US-3.2).
    public int? TeamLeaderId { get; set; }
    public User? TeamLeader { get; set; }
    public DateTime? TeamLeaderApprovedAt { get; set; }
}