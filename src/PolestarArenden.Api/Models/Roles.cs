namespace PolestarArenden.Api.Models;

// De tre rollerna. Används i JWT och i [Authorize(Roles = ...)].
public static class Roles
{
    public const string WorkshopAdvisor = "WorkshopAdvisor";
    public const string Handler = "Handler";
    public const string TeamLeader = "TeamLeader";
}