using MediatR;
using Tawseelah.Domain.Events;

namespace Tawseelah.Application.Abstractions;

public sealed class DomainEventNotification<TDomainEvent> : INotification
    where TDomainEvent : IDomainEvent
{
    public TDomainEvent DomainEvent { get; }

    public DomainEventNotification(TDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);//a Polish Defenseve
        DomainEvent = domainEvent;
    }
}