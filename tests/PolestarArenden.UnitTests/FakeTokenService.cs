using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

// En enkel ersättare för TokenService, så att AuthService kan testas för sig.
public class FakeTokenService : ITokenService
{
    public const string Token = "fake-token";

    public (string Token, DateTime ExpiresAt) CreateToken(User user)
        => (Token, DateTime.UtcNow.AddHours(1));
}