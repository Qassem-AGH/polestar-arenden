using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PolestarArenden.Api.Errors;

// Gör om undantag till ProblemDetails, så att alla fel har samma format.
public class ErrorHandler(ILogger<ErrorHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails problem = exception switch
        {
            NotFoundException e => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = e.Message,
            },
            ForbiddenException e => new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = e.Message,
            },
            ConflictException e => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = e.Message,
            },
            BusinessRuleException e => new ValidationProblemDetails(
                new Dictionary<string, string[]> { [e.Field] = [e.Message] })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Ett eller flera fält är fel.",
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Något gick fel. Försök igen senare.",
            },
        };

        // Oväntade fel loggas, men detaljerna skickas aldrig till klienten.
        if (problem.Status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Oväntat fel");

        context.Response.StatusCode = problem.Status!.Value;
        await context.Response.WriteAsJsonAsync(problem, problem.GetType(),
            options: null, contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}