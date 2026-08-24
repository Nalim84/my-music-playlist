using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MMP.Application.Common.Exceptions;
using MMP.Domain.Exceptions;

namespace MMP.Api.Common;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = Map(exception);

        if (status >= StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception");
        else
            logger.LogInformation("Request failed: {Message}", exception.Message);

        context.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status >= StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message
            }
        });
    }

    private static (int Status, string Title) Map(Exception exception) => exception switch
    {
        InvalidCredentialsException => (StatusCodes.Status401Unauthorized, "Authentication failed"),
        UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Authentication failed"),
        NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
        EmailAlreadyInUseException => (StatusCodes.Status409Conflict, "E-mail already registered"),

        DuplicateTrackException => (StatusCodes.Status409Conflict, "Track already in playlist"),
        PlaylistCapacityExceededException => (StatusCodes.Status409Conflict, "Playlist is full"),

        ValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
        DomainException => (StatusCodes.Status400BadRequest, "Business rule violated"),

        _ => (StatusCodes.Status500InternalServerError, "Internal server error")
    };
}
