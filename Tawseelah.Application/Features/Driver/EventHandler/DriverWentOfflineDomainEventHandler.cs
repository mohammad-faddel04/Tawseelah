using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Driver.EventHandlers;

public sealed class DriverWentOfflineDomainEventHandler
    : INotificationHandler<DomainEventNotification<DriverWentOfflineDomainEvent>>
{
    private readonly IDriverLocationCache _driverLocationCache;
    private readonly ILogger<DriverWentOfflineDomainEventHandler> _logger;

    public DriverWentOfflineDomainEventHandler(
        IDriverLocationCache driverLocationCache,
        ILogger<DriverWentOfflineDomainEventHandler> logger)
    {
        _driverLocationCache = driverLocationCache;
        _logger = logger;
    }

    public async Task Handle(
        DomainEventNotification<DriverWentOfflineDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        try
        {
            await _driverLocationCache.RemoveLocationAsync(domainEvent.DriverId, cancellationToken);

            _logger.LogInformation(
                "Driver {DriverId} went offline and was removed from location cache.",
                domainEvent.DriverId);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to remove offline Driver {DriverId} from location cache.",
                domainEvent.DriverId);
        }
    }
}