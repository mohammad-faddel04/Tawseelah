using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.Driver.Queries.DTOs;

public sealed record PendingRideOfferResponse(
    Guid RideId,
    string PickupLocation,
    string DropoffLocation,
    double PickupLatitude,
    double PickupLongitude,
    double DropoffLatitude,
    double DropoffLongitude,
    decimal Fare,
    string Currency,
    RideStatus Status,
    DateTimeOffset RequestedAt,
    DateTimeOffset ExpiresAt);
