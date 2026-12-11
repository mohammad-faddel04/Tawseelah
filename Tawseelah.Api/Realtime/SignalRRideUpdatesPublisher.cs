using Microsoft.AspNetCore.SignalR;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Api.Realtime;

public sealed class SignalRRideUpdatesPublisher : IRideUpdatesPublisher
{
    private readonly IHubContext<RideHub, IRideClient> _hubContext;
    private readonly ILogger<SignalRRideUpdatesPublisher> _logger;

    public SignalRRideUpdatesPublisher(
        IHubContext<RideHub, IRideClient> hubContext,
        ILogger<SignalRRideUpdatesPublisher> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task PublishRideUpdateAsync(
        RideUpdate update,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await _hubContext.Clients
            .Group(RideHub.RideGroup(update.RideId))
            .RideUpdated(update);

        _logger.LogDebug(
            "Sent SignalR RideUpdated for Ride {RideId} (Status: {Status}).",
            update.RideId,
            update.Status);
    }

    public async Task PublishOfferAsync(
        Guid driverId,
        RideOffer offer,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await _hubContext.Clients
            .Group(RideHub.DriverGroup(driverId))
            .OfferReceived(offer);

        _logger.LogDebug(
            "Sent SignalR OfferReceived for Ride {RideId} to Driver {DriverId}.",
            offer.RideId,
            driverId);
    }

    public async Task PublishDriverLocationAsync(
        Guid rideId,
        Guid driverId,
        Location location,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var payload = new DriverLocationUpdate(
            rideId,
            driverId,
            location.Latitude,
            location.Longitude);

        await _hubContext.Clients
            .Group(RideHub.RideGroup(rideId))
            .DriverLocationUpdated(payload);
    }
}