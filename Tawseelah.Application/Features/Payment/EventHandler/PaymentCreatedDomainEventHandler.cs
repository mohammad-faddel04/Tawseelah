using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Payment.EventHandlers;

public sealed class PaymentCreatedDomainEventHandler
    : INotificationHandler<DomainEventNotification<PaymentCreatedDomainEvent>>
{
    private readonly ILogger<PaymentCreatedDomainEventHandler> _logger;

    public PaymentCreatedDomainEventHandler(ILogger<PaymentCreatedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(
        DomainEventNotification<PaymentCreatedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        _logger.LogInformation(
            "Payment {PaymentId} created for Ride {RideId} (Rider {RiderId}) with amount {Amount} {Currency} at {OccurredOn}.",
            domainEvent.PaymentId,
            domainEvent.RideId,
            domainEvent.RiderId,
            domainEvent.Amount.Amount,
            domainEvent.Amount.CurrencyCode,
            domainEvent.OccurredOn);

        return Task.CompletedTask;
    }
}