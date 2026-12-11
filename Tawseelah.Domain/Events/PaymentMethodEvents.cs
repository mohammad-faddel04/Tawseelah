using System;

namespace Tawseelah.Domain.Events;

public record PaymentMethodCreatedDomainEvent(
    Guid PaymentMethodId,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record PaymentMethodDefaultChangedDomainEvent(
    Guid PaymentMethodId,
    bool IsDefault,
    DateTimeOffset OccurredOn) : IDomainEvent;
