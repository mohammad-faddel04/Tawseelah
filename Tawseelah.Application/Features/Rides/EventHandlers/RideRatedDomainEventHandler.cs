using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Rides.EventHandlers;

public sealed class RideRatedDomainEventHandler
    : INotificationHandler<DomainEventNotification<RideRatedDomainEvent>>
{
    private readonly IRideRepository _rideRepository;
    private readonly IRideUpdatesPublisher _rideUpdatesPublisher;
    private readonly ILogger<RideRatedDomainEventHandler> _logger;

    public RideRatedDomainEventHandler(
        IRideRepository rideRepository,
        IRideUpdatesPublisher rideUpdatesPublisher,
        ILogger<RideRatedDomainEventHandler> logger)
    {
        _rideRepository = rideRepository;
        _rideUpdatesPublisher = rideUpdatesPublisher;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<RideRatedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;
        var ride = await _rideRepository.GetByIdAsync(domainEvent.RideId, cancellationToken);
        if (ride is null)
        {
            _logger.LogWarning(
                "Ride {RideId} was not found when handling RideRatedDomainEvent.",
                domainEvent.RideId);
            return;
        }

        var update = new RideUpdate(
            RideId: ride.Id,
            RiderId: ride.RiderId,
            DriverId: ride.DriverId,
            Status: ride.Status.ToString(),
            PickupAddress: ride.PickupLocation,
            DropoffAddress: ride.DropoffLocation,
            PickupLatitude: ride.PickupCoordinates.Latitude,
            PickupLongitude: ride.PickupCoordinates.Longitude,
            DropoffLatitude: ride.DropoffCoordinates.Latitude,
            DropoffLongitude: ride.DropoffCoordinates.Longitude,
            Fare: ride.Fare.Amount,
            Currency: ride.Fare.CurrencyCode,
            UpdatedAt: domainEvent.OccurredOn,
            Driver: null,
            RatingStars: domainEvent.Stars);

        try
        {
            await _rideUpdatesPublisher.PublishRideUpdateAsync(update, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to publish RideRated update for Ride {RideId}.",
                domainEvent.RideId);
        }

        _logger.LogInformation(
            "Ride {RideId} rated {Stars} stars by User {RaterId} for User {RatedUserId} at {OccurredOn}.",
            domainEvent.RideId,
            domainEvent.Stars,
            domainEvent.RaterId,
            domainEvent.RatedUserId,
            domainEvent.OccurredOn);

        return;
    }
}