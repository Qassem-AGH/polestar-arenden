namespace PolestarArenden.Api.Errors;

// Fel som tjänsterna kastar. ErrorHandler gör om dem till rätt HTTP-svar.

// 404 – finns inte, eller användaren får inte veta att det finns.
public class NotFoundException(string message) : Exception(message);

// 403 – användaren får se ärendet men inte göra det här, till exempel ändra ett inskickat ärende.
public class ForbiddenException(string message) : Exception(message);

// 409 – åtgärden krockar med ärendets nuvarande status.
public class ConflictException(string message) : Exception(message);

// 400 – en affärsregel bryts, till exempel för stort belopp.
public class BusinessRuleException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}