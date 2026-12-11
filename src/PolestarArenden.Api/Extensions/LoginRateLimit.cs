using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace PolestarArenden.Api.Extensions;

// Gräns för inloggningsförsök. Gör det svårt att gissa lösenord genom att prova många gånger.
public static class LoginRateLimit
{
    public const string PolicyName = "login";

    // 5 försök per minut och IP-adress, om inget annat står i konfigurationen (LoginRateLimit:PermitLimit).
    private const int DefaultPermitLimit = 5;

    public static IServiceCollection AddLoginRateLimit(this IServiceCollection services)
    {
        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(PolicyName, httpContext =>
            {
                // Läses vid anropet, så att integrationstesterna kan ändra gränsen.
                var permitLimit = httpContext.RequestServices.GetRequiredService<IConfiguration>()
                    .GetValue("LoginRateLimit:PermitLimit", DefaultPermitLimit);

                // Varje IP-adress har sin egen räknare. Både rätta och fel försök räknas.
                var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "okänd";

                return RateLimitPartition.GetFixedWindowLimiter(ipAddress, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                });
            });

            // Svaret blir ProblemDetails, som alla andra fel, så att webbappen kan visa texten.
            options.OnRejected = async (context, _) =>
            {
                context.HttpContext.Response.Headers.RetryAfter = "60";
                await Results.Problem(
                        title: "För många inloggningsförsök. Vänta en minut och försök igen.",
                        statusCode: StatusCodes.Status429TooManyRequests)
                    .ExecuteAsync(context.HttpContext);
            };
        });
    }
}