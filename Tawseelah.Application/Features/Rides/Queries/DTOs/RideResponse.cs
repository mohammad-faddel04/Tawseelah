using Tawseelah.Domain.Enums;
namespace Tawseelah.Application.Features.Rides.Queries.DTOs;

public sealed record RideResponse(
    Guid RideId,
    RideStatus Status,
    
    // Locations
    string PickupLocationName,
    string DropoffLocationName,
    
    // Money
    decimal FareAmount,
    string Currency, // e.g., "JOD"
    
    // Time tracking
    DateTimeOffset RequestedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    
    // Backend calculates this so the frontend doesn't have to!
    double? DurationInMinutes 
);