using System.ComponentModel.DataAnnotations;

namespace PolestarArenden.Api.Dtos;

public class LoginRequest
{
    [Required(ErrorMessage = "E-post krävs.")]
    [EmailAddress(ErrorMessage = "Ogiltig e-postadress.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lösenord krävs.")]
    public string Password { get; set; } = string.Empty;
}

public record UserDto(int Id, string Name, string Email, string Role, int? WorkshopId);

public record LoginResponse(string Token, DateTime ExpiresAt, UserDto User);