using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using   Tawseelah.Domain.ValueObjects;
namespace Tawseelah.Infrastructure;
internal sealed class LoggingRideUpdatesPublisher:IRideUpdatesPublisher
{
    private readonly ILogger<LoggingRideUpdatesPublisher> _logger;
    public LoggingRideUpdatesPublisher(ILogger<LoggingRideUpdatesPublisher> logger)
    {
        _logger=logger;
    }
    public Task PublishRideUpdateAsync(RideUpdate update,CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "[RideUpdate] Ride {RideId} -> Status: {Status}, Rider: {RiderId}, Driver: {DriverId}, Fare: {Fare} {Currency}",
            update.RideId,
            update.Status,
            update.RiderId,
            update.DriverId,
            update.Fare,
            update.Currency
        );
        return Task.CompletedTask;
    }

    public Task PublishOfferAsync(Guid driverId, RideOffer offer, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[RideOffer] Driver {DriverId} offered Ride {RideId} ({DistanceKm} km, {Fare} {Currency}, expires {ExpiresAt})",
            driverId,
            offer.RideId,
            offer.DistanceKm,
            offer.Fare,
            offer.Currency,
            offer.ExpiresAt);

        return Task.CompletedTask;
    }

    public Task PublishDriverLocationAsync(
        Guid rideId,
        Guid driverId,
        Location location,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[DriverLocation] Ride {RideId}, Driver {DriverId} -> ({Latitude}, {Longitude})",
            rideId,
            driverId,
            location.Latitude,
            location.Longitude);

        return Task.CompletedTask;
    }
}