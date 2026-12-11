using System.Collections.Generic;
using Tawseelah.Domain.Events;
namespace Tawseelah.Domain.Entities;

public abstract class AggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    public void ClearDomainEvents(IEnumerable<IDomainEvent> domainEvents)
    {
        foreach (var domainEvent in domainEvents)
        {
            var index = _domainEvents.FindIndex(
                pendingEvent => ReferenceEquals(pendingEvent, domainEvent));
            if (index >= 0)
            {
                _domainEvents.RemoveAt(index);
            }
        }
    }
}