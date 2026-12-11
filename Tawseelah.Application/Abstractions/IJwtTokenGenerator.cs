namespace Tawseelah.Application.Abstractions;

public interface IJwtTokenGenerator
{
    GeneratedJwtToken GenerateToken(Guid userId, string role);
}

public sealed record GeneratedJwtToken(string AccessToken, DateTimeOffset ExpiresAt);
