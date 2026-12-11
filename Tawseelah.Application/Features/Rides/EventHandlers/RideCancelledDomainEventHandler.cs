using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Rides.EventHandlers;

public sealed class RideCancelledDomainEventHandler
    : INotificationHandler<DomainEventNotification<RideCancelledDomainEvent>>
{
    private readonly IRideRepository _rideRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IRideUpdatesPublisher _rideUpdatesPublisher;
    private readonly ILogger<RideCancelledDomainEventHandler> _logger;

    public RideCancelledDomainEventHandler(
        IRideRepository rideRepository,
        IDriverRepository driverRepository,
        IVehicleRepository vehicleRepository,
        IRideUpdatesPublisher rideUpdatesPublisher,
        ILogger<RideCancelledDomainEventHandler> logger)
    {
        _rideRepository = rideRepository;
        _driverRepository = driverRepository;
        _vehicleRepository = vehicleRepository;
        _rideUpdatesPublisher = rideUpdatesPublisher;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<RideCancelledDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        var ride = await _rideRepository.GetByIdAsync(domainEvent.RideId, cancellationToken);
        if (ride is null)
        {
            _logger.LogWarning(
                "Ride {RideId} was not found when handling RideCancelledDomainEvent.",
                domainEvent.RideId);
            return;
        }

        DriverSummary? driverSummary = null;
        if (domainEvent.DriverId.HasValue)
        {
            var driver = await _driverRepository.GetByIdAsync(domainEvent.DriverId.Value, cancellationToken);
            if (driver is not null)
            {
                var vehicle = driver.VehicleId != Guid.Empty
                    ? await _vehicleRepository.GetByIdAsync(driver.VehicleId, cancellationToken)
                    : null;

                driverSummary = new DriverSummary(
                    Id: driver.Id,
                    FirstName: driver.FirstName,
                    LastName: driver.LastName,
                    PhoneNumber: driver.PhoneNumber,
                    Rating: driver.AverageRating,
                    Vehicle: vehicle is not null ? $"{vehicle.Make} {vehicle.Model}" : string.Empty,
                    Color: vehicle?.Color ?? string.Empty,
                    LicensePlate: vehicle?.LicensePlate ?? string.Empty);
            }
        }

        var update = new RideUpdate(
            RideId: ride.Id,
            RiderId: ride.RiderId,
            DriverId: domainEvent.DriverId,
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
            Driver: driverSummary);

        try
        {
            await _rideUpdatesPublisher.PublishRideUpdateAsync(update, cancellationToken);

            _logger.LogInformation(
                "Published RideCancelled update for Ride {RideId} (Reason: {Reason}).",
                domainEvent.RideId,
                domainEvent.Reason);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to publish RideCancelled update for Ride {RideId}.",
                domainEvent.RideId);
        }
    }
}