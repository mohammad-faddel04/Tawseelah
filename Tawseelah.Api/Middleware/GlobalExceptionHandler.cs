using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;

namespace Tawseelah.Api.Middleware;

// Central safety net for any unhandled exception thrown anywhere in the HTTP pipeline
// (Controllers -> MediatR -> ValidationBehavior -> Domain -> EF Core).
// Note: Expected business failures return Result.Failure(...) and are handled in controllers, not here.
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Guard 1: If headers/body bytes were already sent to the client, it's too late
        // to change the status code or write a JSON error. Return false so the server aborts cleanly.
        if (httpContext.Response.HasStarted)
        {
            logger.LogWarning(exception, "Response has already started; cannot write error response.");
            return false;
        }

        // Guard 2: Client disconnected or closed the tab mid-request.
        // We check RequestAborted specifically so we don't confuse a client cancel with an internal timeout.
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation("Request was cancelled by the client.");
            httpContext.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            return true; // Handled; don't fall through to 500 or pollute error logs.
        }

        if (exception is DbUpdateConcurrencyException or OptimisticConcurrencyException)
        {
            logger.LogWarning(exception, "A concurrent update conflicted with this request.");

            var conflictProblem = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflict",
                Detail = "The resource was changed by another request. Reload it and try again.",
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
            await httpContext.Response.WriteAsJsonAsync(conflictProblem, cancellationToken);
            return true;
        }

        // Expected validation failure thrown by our MediatR ValidationBehavior (FluentValidation).
        if (exception is ValidationException validationException)
        {
            logger.LogWarning(validationException, "Validation failed: {Message}", validationException.Message);

            // Reshape flat FluentValidation errors into { "FieldName": ["Error 1", "Error 2"] }
            // so it matches ASP.NET Core's standard ValidationProblemDetails format.
            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            var validationProblem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Failed",
                Detail = "One or more validation errors occurred."
            };

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(validationProblem, cancellationToken);
            return true; // Returning true stops the exception pipeline here.
        }

        // Fallback: Truly unexpected crash (DB down, null reference, bug).
        // Log the full exception details internally for debugging, but return a generic
        // message to the client so we never leak stack traces or internal DB details.
        logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);

        var serverProblem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Server Error",
            Detail = "An unexpected error occurred."
        };

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(serverProblem, cancellationToken);
        return true;
    }
}