using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.Driver.Queries.DTOs;

public sealed record DriverActiveRideResponse(
    Guid RideId,
    RideStatus Status,
    Guid RiderId,
    string PickupLocation,
    string DropoffLocation,
    double PickupLatitude,
    double PickupLongitude,
    double DropoffLatitude,
    double DropoffLongitude,
    decimal Fare,
    string Currency,
    DateTimeOffset RequestedAt,
    DateTimeOffset? DriverArrivedAt,
    DateTimeOffset? StartedAt);
