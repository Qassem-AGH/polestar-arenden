using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}