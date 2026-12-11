using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Rides.EventHandlers;

public sealed class RideCompletedDomainEventHandler
    : INotificationHandler<DomainEventNotification<RideCompletedDomainEvent>>
{
    private readonly IRideRepository _rideRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IRideUpdatesPublisher _rideUpdatesPublisher;
    private readonly ILogger<RideCompletedDomainEventHandler> _logger;

    public RideCompletedDomainEventHandler(
        IRideRepository rideRepository,
        IDriverRepository driverRepository,
        IVehicleRepository vehicleRepository,
        IRideUpdatesPublisher rideUpdatesPublisher,
        ILogger<RideCompletedDomainEventHandler> logger)
    {
        _rideRepository = rideRepository;
        _driverRepository = driverRepository;
        _vehicleRepository = vehicleRepository;
        _rideUpdatesPublisher = rideUpdatesPublisher;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<RideCompletedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        var ride = await _rideRepository.GetByIdAsync(domainEvent.RideId, cancellationToken);
        if (ride is null)
        {
            _logger.LogWarning(
                "Ride {RideId} was not found when handling RideCompletedDomainEvent.",
                domainEvent.RideId);
            return;
        }

        DriverSummary? driverSummary = null;
        var driver = await _driverRepository.GetByIdAsync(domainEvent.DriverId, cancellationToken);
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
            Fare: domainEvent.FinalFare.Amount,
            Currency: domainEvent.FinalFare.CurrencyCode,
            UpdatedAt: domainEvent.OccurredOn,
            Driver: driverSummary);

        try
        {
            await _rideUpdatesPublisher.PublishRideUpdateAsync(update, cancellationToken);

            _logger.LogInformation(
                "Published RideCompleted update for Ride {RideId} with final fare {Amount} {Currency}.",
                domainEvent.RideId,
                domainEvent.FinalFare.Amount,
                domainEvent.FinalFare.CurrencyCode);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to publish RideCompleted update for Ride {RideId}.",
                domainEvent.RideId);
        }
    }
}