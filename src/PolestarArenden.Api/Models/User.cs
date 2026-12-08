namespace PolestarArenden.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    // Bara verkstadsrådgivare hör till en verkstad. Handläggare och teamledare har null.
    public int? WorkshopId { get; set; }
    public Workshop? Workshop { get; set; }
}