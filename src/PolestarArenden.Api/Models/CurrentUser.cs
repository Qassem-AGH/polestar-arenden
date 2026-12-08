namespace PolestarArenden.Api.Models;

// Den inloggade användaren, läst från token.
public record CurrentUser(int Id, string Role, int? WorkshopId);