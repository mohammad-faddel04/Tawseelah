using MediatR;
using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Features.Payment.EventHandlers;

public sealed class PaymentSucceededDomainEventHandler
    : INotificationHandler<DomainEventNotification<PaymentSucceededDomainEvent>>
{
    private readonly ILogger<PaymentSucceededDomainEventHandler> _logger;

    public PaymentSucceededDomainEventHandler(ILogger<PaymentSucceededDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(
        DomainEventNotification<PaymentSucceededDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        _logger.LogInformation(
            "Payment {PaymentId} succeeded (Ref: {ProviderReference}) for {Amount} {Currency} at {OccurredOn}.",
            domainEvent.PaymentId,
            domainEvent.ProviderReference,
            domainEvent.Amount.Amount,
            domainEvent.Amount.CurrencyCode,
            domainEvent.OccurredOn);

        return Task.CompletedTask;
    }
}