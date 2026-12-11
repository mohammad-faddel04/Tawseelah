using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Driver.EventHandlers;

public sealed class DriverSuspendedDomainEventHandler
    : INotificationHandler<DomainEventNotification<DriverSuspendedDomainEvent>>
{
    private readonly IDriverLocationCache _driverLocationCache;
    private readonly ILogger<DriverSuspendedDomainEventHandler> _logger;

    public DriverSuspendedDomainEventHandler(
        IDriverLocationCache driverLocationCache,
        ILogger<DriverSuspendedDomainEventHandler> logger)
    {
        _driverLocationCache = driverLocationCache;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<DriverSuspendedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        try
        {
            await _driverLocationCache.RemoveLocationAsync(domainEvent.DriverId, cancellationToken);

            _logger.LogWarning(
                "Driver {DriverId} was suspended at {OccurredOn} and evicted from location cache.",
                domainEvent.DriverId,
                domainEvent.OccurredOn);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to evict suspended Driver {DriverId} from location cache.",
                domainEvent.DriverId);
        }
    }
}