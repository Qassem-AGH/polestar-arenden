using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Services;

public class AuthService(AppDbContext db, ITokenService tokenService) : IAuthService
{
    private readonly PasswordHasher<User> _hasher = new();

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email);

        // Samma svar för fel e-post och fel lösenord, så att ingen kan ta reda på vilka konton som finns.
        if (user is null)
            return null;

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return null;

        var (token, expiresAt) = tokenService.CreateToken(user);
        var userDto = new UserDto(user.Id, user.Name, user.Email, user.Role, user.WorkshopId);
        return new LoginResponse(token, expiresAt, userDto);
    }
}