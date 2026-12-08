namespace PolestarArenden.Api.Models;

// En rad i ärendets historik: vem som ändrade status och när.
public class CaseEvent
{
    public int Id { get; set; }

    public int CaseId { get; set; }
    public Case? Case { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public string? FromStatus { get; set; }
    public string ToStatus { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}