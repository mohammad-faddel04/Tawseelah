using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
namespace Tawseelah.Api.Controllers;

[ApiController]
public abstract class ApiController(
    ISender sender,
    ICurrentUserService currentUserService) : ControllerBase
{
    // Exposes MediatR's ISender (lighter than IMediator) to all child controllers
    protected ISender Sender => sender;
    protected Guid CurrentUserId => currentUserService.UserId ?? Guid.Empty;
    protected bool IsAdmin => currentUserService.IsInRole("Admin");

    protected IActionResult? RequireOwnerOrAdmin(Guid ownerId)
    {
        if (currentUserService.UserId is not Guid userId)
        {
            return HandleFailure(Result.Failure(
                "A valid authenticated user is required.",
                ResultErrorType.Unauthorized));
        }

        return IsAdmin || ownerId == userId
            ? null
            : HandleFailure(Result.Failure(
                "You are not allowed to access this resource.",
                ResultErrorType.Forbidden));
    }

    // Converts a domain/application Result.Failure(string) into a standard RFC 7807 ProblemDetails response.
    protected IActionResult HandleFailure(Result result)
    {
        if(result.IsSuccess)
        {
            throw new InvalidOperationException("Cannot handle failure for a successful result.");
        }

        var (statusCode, title) = result.ErrorType switch
        {
            ResultErrorType.NotFound => (StatusCodes.Status404NotFound, "Not Found"),
            ResultErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            ResultErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ResultErrorType.Forbidden => (StatusCodes.Status403Forbidden, "Forbidden"),
            _ => (StatusCodes.Status400BadRequest, "Bad Request")
        };

        return StatusCode(statusCode, new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = result.Error
        });
    }

}