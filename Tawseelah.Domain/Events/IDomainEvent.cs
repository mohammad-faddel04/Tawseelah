using System;
namespace Tawseelah.Domain.Events;

public interface IDomainEvent
{   
    DateTimeOffset OccurredOn { get; }
}