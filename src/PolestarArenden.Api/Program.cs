using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Errors;
using PolestarArenden.Api.Extensions;
using PolestarArenden.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Services-lagret
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICaseService, CaseService>();
builder.Services.AddScoped<IDecisionService, DecisionService>();
builder.Services.AddScoped<IStatsService, StatsService>();
builder.Services.AddScoped<ITeamLeaderService, TeamLeaderService>();

// Felhantering: undantag blir ProblemDetails (404, 409, 400 eller 500)
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ErrorHandler>();

// Inloggning med JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key saknas i konfigurationen.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
        };
    });
builder.Services.AddAuthorization();

// Högst 5 inloggningsförsök per minut och IP-adress (se Extensions/LoginRateLimit.cs).
builder.Services.AddLoginRateLimit();

var app = builder.Build();

// Skapa databasen med migreringar och lägg in testdata.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.IsRelational())
        db.Database.Migrate();
    else
        db.Database.EnsureCreated();

    DbSeeder.Seed(db);

    // Påhittade ärenden till demon. Integrationstesterna stänger av det (se ApiFactory).
    if (app.Configuration.GetValue("SeedDemoData", false))
        DbSeeder.SeedDemoCases(db);
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Webbappen (React) byggs till wwwroot och skickas från samma adress som API:t.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Okända adresser under /api ger 404. Alla andra adresser går till webbappen,
// som själv visar rätt vy (React Router), till exempel /cases/1001.
app.MapFallback("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();

// Gör Program synlig för integrationstesterna (WebApplicationFactory).
public partial class Program { }