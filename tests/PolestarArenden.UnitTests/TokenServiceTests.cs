using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

public class TokenServiceTests
{
    private const string Key = "test-key-som-ar-minst-32-tecken-lang-123";
    private const string Issuer = "PolestarArenden";

    private static TokenService CreateService()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = Key,
                ["Jwt:Issuer"] = Issuer,
                ["Jwt:Audience"] = Issuer,
                ["Jwt:ExpiresMinutes"] = "30",
            })
            .Build();

        return new TokenService(config);
    }

    // Kontrollerar token på samma sätt som API:et gör.
    private static ClaimsPrincipal Validate(string token, string key = Key)
    {
        var parameters = new TokenValidationParameters
        {
            ValidIssuer = Issuer,
            ValidAudience = Issuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        };

        return new JwtSecurityTokenHandler().ValidateToken(token, parameters, out _);
    }

    private static User Handler() =>
        new() { Id = 7, Name = "Sara Lindberg", Email = "sara@arenden.test", Role = Roles.Handler };

    [Fact]
    public void CreateToken_ContainsUserIdAndRole()
    {
        var (token, _) = CreateService().CreateToken(Handler());

        var principal = Validate(token);

        Assert.Equal("7", principal.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.Equal(Roles.Handler, principal.FindFirstValue(ClaimTypes.Role));
    }

    [Fact]
    public void CreateToken_ForWorkshopAdvisor_ContainsWorkshopId()
    {
        var advisor = new User
        {
            Id = 1,
            Name = "Erik Andersson",
            Email = "erik@goteborg.verkstad.test",
            Role = Roles.WorkshopAdvisor,
            WorkshopId = 3,
        };

        var (token, _) = CreateService().CreateToken(advisor);

        Assert.Equal("3", Validate(token).FindFirstValue("workshopId"));
    }

    [Fact]
    public void CreateToken_ForHandler_HasNoWorkshopId()
    {
        var (token, _) = CreateService().CreateToken(Handler());

        Assert.Null(Validate(token).FindFirst("workshopId"));
    }

    [Fact]
    public void CreateToken_ExpiresAfterConfiguredMinutes()
    {
        var before = DateTime.UtcNow;

        var (_, expiresAt) = CreateService().CreateToken(Handler());

        Assert.InRange(expiresAt, before.AddMinutes(29), before.AddMinutes(31));
    }

    [Fact]
    public void Token_ValidatedWithWrongKey_IsRejected()
    {
        var (token, _) = CreateService().CreateToken(Handler());

        Assert.ThrowsAny<SecurityTokenException>(
            () => Validate(token, "en-helt-annan-nyckel-som-ocksa-ar-lang-456"));
    }
}