using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Abstractions;

public interface IRideUpdatesPublisher
{
    Task PublishRideUpdateAsync(RideUpdate update, CancellationToken cancellationToken = default);
    Task PublishOfferAsync(Guid driverId, RideOffer offer, CancellationToken cancellationToken = default);
    Task PublishDriverLocationAsync(
        Guid rideId,
        Guid driverId,
        Location location,
        CancellationToken cancellationToken = default);
}

public sealed record RideOffer(
    Guid RideId,
    string PickupAddress,
    string DropoffAddress,
    double DistanceKm,
    decimal Fare,
    string Currency,
    DateTimeOffset ExpiresAt);

public sealed record RideUpdate(
    Guid RideId,
    Guid RiderId,
    Guid? DriverId,
    string Status,
    string PickupAddress,
    string DropoffAddress,
    double PickupLatitude,
    double PickupLongitude,
    double DropoffLatitude,
    double DropoffLongitude,
    decimal Fare,
    string Currency,
    DateTimeOffset UpdatedAt,
    DriverSummary? Driver,
    string? PaymentStatus = null,
    int? RatingStars = null);

public sealed record DriverSummary(
    Guid Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    double Rating,
    string Vehicle,
    string Color,
    string LicensePlate);
