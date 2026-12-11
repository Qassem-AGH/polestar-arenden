using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Extensions;
using PolestarArenden.Api.Services;

namespace PolestarArenden.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    // POST /api/auth/login – för många försök från samma IP-adress ger 429
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(LoginRateLimit.PolicyName)]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var response = await authService.LoginAsync(request);
        if (response is null)
            return Problem(title: "Fel e-post eller lösenord.", statusCode: StatusCodes.Status401Unauthorized);

        return Ok(response);
    }

    // GET /api/auth/me – visar vem som är inloggad, utifrån token
    [HttpGet("me")]
    [Authorize]
    public ActionResult<UserDto> Me()
    {
        var workshopId = User.FindFirstValue("workshopId");

        return new UserDto(
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            User.FindFirstValue(ClaimTypes.Name)!,
            User.FindFirstValue(ClaimTypes.Email)!,
            User.FindFirstValue(ClaimTypes.Role)!,
            workshopId is null ? null : int.Parse(workshopId));
    }
}