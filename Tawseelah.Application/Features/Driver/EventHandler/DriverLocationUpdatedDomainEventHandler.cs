using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Driver.EventHandlers;

public sealed class DriverLocationUpdatedDomainEventHandler
    : INotificationHandler<DomainEventNotification<DriverLocationUpdatedDomainEvent>>
{
    private readonly IDriverLocationCache _driverLocationCache;
    private readonly IRideRepository _rideRepository;
    private readonly IRideUpdatesPublisher _rideUpdatesPublisher;
    private readonly ILogger<DriverLocationUpdatedDomainEventHandler> _logger;

    public DriverLocationUpdatedDomainEventHandler(
        IDriverLocationCache driverLocationCache,
        IRideRepository rideRepository,
        IRideUpdatesPublisher rideUpdatesPublisher,
        ILogger<DriverLocationUpdatedDomainEventHandler> logger)
    {
        _driverLocationCache = driverLocationCache;
        _rideRepository = rideRepository;
        _rideUpdatesPublisher = rideUpdatesPublisher;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<DriverLocationUpdatedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        try
        {
            await _driverLocationCache.UpsertLocationAsync(
                domainEvent.DriverId,
                domainEvent.NewLocation,
                domainEvent.OccurredOn,
                cancellationToken);

            var activeRide = await _rideRepository.GetActiveRideByDriverIdAsync(
                domainEvent.DriverId,
                cancellationToken);

            if (activeRide is not null)
            {
                await _rideUpdatesPublisher.PublishDriverLocationAsync(
                    activeRide.Id,
                    domainEvent.DriverId,
                    domainEvent.NewLocation,
                    cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to sync location update for Driver {DriverId}.",
                domainEvent.DriverId);
        }
    }
}