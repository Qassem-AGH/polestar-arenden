using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

public class AuthServiceTests
{
    // Varje test får en egen databas i minnet med testkontona.
    private static AuthService CreateService()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options);
        DbSeeder.Seed(db);

        return new AuthService(db, new FakeTokenService());
    }

    [Fact]
    public async Task LoginAsync_WithCorrectPassword_ReturnsTokenAndUser()
    {
        var request = new LoginRequest { Email = "erik@goteborg.verkstad.test", Password = DbSeeder.TestPassword };

        var result = await CreateService().LoginAsync(request);

        Assert.NotNull(result);
        Assert.Equal(FakeTokenService.Token, result.Token);
        Assert.Equal(Roles.WorkshopAdvisor, result.User.Role);
        Assert.NotNull(result.User.WorkshopId);
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ReturnsNull()
    {
        var request = new LoginRequest { Email = "erik@goteborg.verkstad.test", Password = "fel-losenord" };

        var result = await CreateService().LoginAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_WithUnknownEmail_ReturnsNull()
    {
        var request = new LoginRequest { Email = "finns.inte@arenden.test", Password = DbSeeder.TestPassword };

        var result = await CreateService().LoginAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_EmailWithCapitalLettersAndSpaces_StillWorks()
    {
        var request = new LoginRequest { Email = "  ERIK@Goteborg.Verkstad.test ", Password = DbSeeder.TestPassword };

        var result = await CreateService().LoginAsync(request);

        Assert.NotNull(result);
    }
}