using System.ComponentModel.DataAnnotations;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Dtos;

public class TeamLeaderApprovalRequest
{
    [Required(ErrorMessage = "Val krävs.")]
    [AllowedValues(TeamLeaderActions.Approve, TeamLeaderActions.SendBack,
        ErrorMessage = "Val ska vara Approve eller SendBack.")]
    public string Action { get; set; } = string.Empty;

    // Krävs när teamledaren skickar tillbaka beslutet. Kontrolleras i TeamLeaderService.
    [MaxLength(2000, ErrorMessage = "Kommentaren får vara högst 2000 tecken.")]
    public string? Comment { get; set; }
}

// En rad i listan "Väntar på ditt godkännande".
public record PendingApprovalDto(
    int CaseId,
    string WorkshopName,
    string CarModel,
    string Outcome,
    string Type,
    decimal ApprovedAmount,
    string HandlerName,
    DateTime DecidedAt);

public record TeamLeaderApprovalResponse(int CaseId, string Status);