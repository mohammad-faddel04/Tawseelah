namespace Tawseelah.Application.Features.Rider.Queries.DTOs;

public sealed record RiderResponse(
    Guid RiderId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    bool IsActive,
    double AverageRating);
