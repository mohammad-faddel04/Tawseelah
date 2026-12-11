using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Driver.EventHandlers;

public sealed class DriverEarningsAddedDomainEventHandler
    : INotificationHandler<DomainEventNotification<DriverEarningsAddedDomainEvent>>
{
    private readonly ILogger<DriverEarningsAddedDomainEventHandler> _logger;

    public DriverEarningsAddedDomainEventHandler(ILogger<DriverEarningsAddedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(
        DomainEventNotification<DriverEarningsAddedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        _logger.LogInformation(
            "Driver {DriverId} credited {Amount} {Currency}. New balance: {NewBalance} {Currency}.",
            domainEvent.DriverId,
            domainEvent.Amount.Amount,
            domainEvent.Amount.CurrencyCode,
            domainEvent.NewBalance.Amount,
            domainEvent.NewBalance.CurrencyCode);

        return Task.CompletedTask;
    }
}