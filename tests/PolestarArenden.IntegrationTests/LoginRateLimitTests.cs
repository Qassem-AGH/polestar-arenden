using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace PolestarArenden.IntegrationTests;

// Samma API som i de andra testerna, men bara 3 inloggningsförsök per minut.
public class LowLoginLimitFactory : ApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        // Läggs till efter ApiFactory, så att 3 vinner över 1000.
        builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?> { ["LoginRateLimit:PermitLimit"] = "3" }));
    }
}

// Gränsen för inloggningsförsök. Varje test startar ett eget API, så att räknaren börjar på noll.
public class LoginRateLimitTests
{
    private static Task<HttpResponseMessage> LoginWithWrongPasswordAsync(HttpClient client) =>
        client.PostAsJsonAsync("/api/auth/login", new { email = TestUsers.Erik, password = "fel" });

    [Fact]
    public async Task Login_FourthAttemptWithinAMinute_Returns429()
    {
        using var factory = new LowLoginLimitFactory();
        var client = factory.CreateClient();
        for (var i = 0; i < 3; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginWithWrongPasswordAsync(client)).StatusCode);

        var response = await LoginWithWrongPasswordAsync(client);

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("För många inloggningsförsök. Vänta en minut och försök igen.", problem!.Title);
    }

    [Fact]
    public async Task Login_AfterTooManyAttempts_OtherEndpointsStillWork()
    {
        using var factory = new LowLoginLimitFactory();
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        for (var i = 0; i < 3; i++)
            await LoginWithWrongPasswordAsync(erik);

        var response = await erik.GetAsync("/api/cases");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_TooManyAttempts_TellsHowLongToWait()
    {
        using var factory = new LowLoginLimitFactory();
        var client = factory.CreateClient();
        for (var i = 0; i < 3; i++)
            await LoginWithWrongPasswordAsync(client);

        var response = await LoginWithWrongPasswordAsync(client);

        Assert.NotNull(response.Headers.RetryAfter);
        Assert.Equal(TimeSpan.FromSeconds(60), response.Headers.RetryAfter.Delta);
    }
}