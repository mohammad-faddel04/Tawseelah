using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Tawseelah.Application.Abstractions;
using Tawseelah.Infrastructure.Authentication;

namespace Tawseelah.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    IWebHostEnvironment environment,
    IJwtTokenGenerator tokenGenerator,
    IOptions<JwtOptions> jwtOptions,
    IRiderRepository riderRepository,
    IDriverRepository driverRepository) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("dev-token")]
    public async Task<IActionResult> CreateDevelopmentToken(
        [FromBody] CreateDevelopmentTokenRequest request,
        CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
            return NotFound();

        if (request.UserId == Guid.Empty ||
            request.Role is not ("Rider" or "Driver" or "Admin"))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid token request",
                Detail = "A non-empty user ID and a supported role are required."
            });
        }

        if (request.Role == "Rider" &&
            await riderRepository.GetByIdAsync(request.UserId, cancellationToken) is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Rider not found"
            });
        }

        if (request.Role == "Driver" &&
            await driverRepository.GetByIdAsync(request.UserId, cancellationToken) is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Driver not found"
            });
        }

        if (request.Role == "Admin" &&
            (!Guid.TryParse(jwtOptions.Value.DevelopmentAdminUserId, out var adminUserId) ||
             adminUserId != request.UserId))
        {
            return Forbid();
        }

        var token = tokenGenerator.GenerateToken(request.UserId, request.Role);
        return Ok(new DevelopmentTokenResponse(token.AccessToken, token.ExpiresAt));
    }
}

public sealed record CreateDevelopmentTokenRequest(Guid UserId, string Role);

public sealed record DevelopmentTokenResponse(string AccessToken, DateTimeOffset ExpiresAt);
