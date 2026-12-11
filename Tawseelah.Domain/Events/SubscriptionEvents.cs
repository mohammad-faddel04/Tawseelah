using System;

namespace Tawseelah.Domain.Events;

public record SubscriptionCreatedDomainEvent(
    Guid SubscriptionId,
    Guid RiderId,
    decimal DiscountPercentage,
    DateTimeOffset ExpiryDate,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record SubscriptionRenewedDomainEvent(
    Guid SubscriptionId,
    int DaysAdded,
    DateTimeOffset NewExpiryDate,
    DateTimeOffset OccurredOn) : IDomainEvent;
