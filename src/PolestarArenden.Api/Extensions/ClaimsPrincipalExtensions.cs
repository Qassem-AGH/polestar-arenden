using System.Security.Claims;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Extensions;

// Hjälpmetoder för att läsa den inloggade användaren från token.
public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Null för handläggare och teamledare, som inte hör till en verkstad.
    public static int? GetWorkshopId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("workshopId");
        return value is null ? null : int.Parse(value);
    }

    public static CurrentUser ToCurrentUser(this ClaimsPrincipal user) =>
        new(user.GetUserId(), user.FindFirstValue(ClaimTypes.Role)!, user.GetWorkshopId());
}