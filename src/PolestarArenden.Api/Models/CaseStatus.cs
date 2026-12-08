namespace PolestarArenden.Api.Models;

// Ärendets status. Värdena sparas på engelska och visas på svenska i webbappen.
public static class CaseStatus
{
    public const string Draft = "Draft";                            // Utkast
    public const string Submitted = "Submitted";                    // Inskickat
    public const string NeedsInfo = "NeedsInfo";                    // Behöver mer information
    public const string AwaitingTeamLeader = "AwaitingTeamLeader";  // Väntar på teamledare
    public const string Decided = "Decided";                        // Beslutat
}