using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Driver.EventHandlers;

public sealed class DriverWentOnlineDomainEventHandler
    : INotificationHandler<DomainEventNotification<DriverWentOnlineDomainEvent>>
{
    private readonly ILogger<DriverWentOnlineDomainEventHandler> _logger;

    public DriverWentOnlineDomainEventHandler(ILogger<DriverWentOnlineDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(
        DomainEventNotification<DriverWentOnlineDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        _logger.LogInformation(
            "Driver {DriverId} went online at {OccurredOn}.",
            domainEvent.DriverId,
            domainEvent.OccurredOn);

        return Task.CompletedTask;
    }
}