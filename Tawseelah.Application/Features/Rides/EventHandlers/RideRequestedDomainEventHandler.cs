using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Features.Rides.Events;

public sealed class RideRequestedDomainEventHandler
    : INotificationHandler<DomainEventNotification<RideRequestedDomainEvent>>
{
    private const double SearchRadiusKm = 5.0;
    private const int MaxDriversToNotify = 10;

    private readonly IRideRepository _rideRepository;
    private readonly IDriverLocationCache _driverLocationCache;
    private readonly IDriverReadPort _driverReadPort;
    private readonly IRideUpdatesPublisher _rideUpdatesPublisher;
    private readonly ILogger<RideRequestedDomainEventHandler> _logger;

    public RideRequestedDomainEventHandler(
        IRideRepository rideRepository,
        IDriverLocationCache driverLocationCache,
        IDriverReadPort driverReadPort,
        IRideUpdatesPublisher rideUpdatesPublisher,
        ILogger<RideRequestedDomainEventHandler> logger)
    {
        _rideRepository = rideRepository;
        _driverLocationCache = driverLocationCache;
        _driverReadPort = driverReadPort;
        _rideUpdatesPublisher = rideUpdatesPublisher;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<RideRequestedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        var ride = await _rideRepository.GetByIdAsync(domainEvent.RideId, cancellationToken);
        if (ride is null)
        {
            _logger.LogWarning(
                "Ride {RideId} was not found while handling {EventName}.",
                domainEvent.RideId,
                nameof(RideRequestedDomainEvent));
            return;
        }

        var rideUpdate = new RideUpdate(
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
            Currency: Money.Currency,
            UpdatedAt: domainEvent.OccurredOn,
            Driver: null);

        try
        {
            await _rideUpdatesPublisher.PublishRideUpdateAsync(rideUpdate, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to publish ride-request update for Ride {RideId}.",
                ride.Id);
        }

        var nearbyDrivers = await _driverLocationCache.GetNearbyActiveDriversAsync(
            ride.PickupCoordinates,
            SearchRadiusKm,
            MaxDriversToNotify,
            cancellationToken);

        var eligibleDriverIds = await _driverReadPort.GetEligibleDriverIdsAsync(
            nearbyDrivers.Select(driver => driver.DriverId).Distinct().ToArray(),
            ride.RequestedCategoryId,
            cancellationToken);
        var eligibleDriverIdSet = eligibleDriverIds.ToHashSet();
        var expiresAt = domainEvent.OccurredOn.Add(RideOfferSettings.OfferLifetime);
        var sentOfferCount = 0;

        foreach (var nearbyDriver in nearbyDrivers)
        {
            if (!eligibleDriverIdSet.Contains(nearbyDriver.DriverId))
                continue;

            var offer = new RideOffer(
                RideId: ride.Id,
                PickupAddress: ride.PickupLocation,
                DropoffAddress: ride.DropoffLocation,
                DistanceKm: nearbyDriver.DistanceKm,
                Fare: ride.Fare.Amount,
                Currency: Money.Currency,
                ExpiresAt: expiresAt);

            try
            {
                await _rideUpdatesPublisher.PublishOfferAsync(
                    nearbyDriver.DriverId,
                    offer,
                    cancellationToken);
                sentOfferCount++;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to publish Ride {RideId} offer to Driver {DriverId}.",
                    ride.Id,
                    nearbyDriver.DriverId);
            }
        }

        _logger.LogInformation(
            "Published ride request {RideId} and sent offers to {DriverCount} nearby drivers.",
            ride.Id,
            sentOfferCount);
    }
}