using PolestarArenden.Api.Dtos;

namespace PolestarArenden.Api.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}