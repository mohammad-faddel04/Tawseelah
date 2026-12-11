using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Payment.EventHandlers;

public sealed class PaymentFailedDomainEventHandler
    : INotificationHandler<DomainEventNotification<PaymentFailedDomainEvent>>
{
    private readonly ILogger<PaymentFailedDomainEventHandler> _logger;

    public PaymentFailedDomainEventHandler(ILogger<PaymentFailedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(
        DomainEventNotification<PaymentFailedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        _logger.LogWarning(
            "Payment {PaymentId} failed for {Amount} {Currency} at {OccurredOn}. Reason: {FailureReason}",
            domainEvent.PaymentId,
            domainEvent.Amount.Amount,
            domainEvent.Amount.CurrencyCode,
            domainEvent.OccurredOn,
            domainEvent.FailureReason);

        return Task.CompletedTask;
    }
}