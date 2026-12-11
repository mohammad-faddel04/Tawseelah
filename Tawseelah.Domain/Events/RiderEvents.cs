using System;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Events;

public record RiderRegisteredDomainEvent(Guid RiderId, DateTimeOffset OccurredOn) : IDomainEvent;

public record RiderFundsAddedDomainEvent(
    Guid RiderId,
    Money Amount,
    Money NewBalance,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record RiderFundsDeductedDomainEvent(
    Guid RiderId,
    Money Amount,
    Money NewBalance,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record RiderPaymentMethodAddedDomainEvent(
    Guid RiderId,
    Guid PaymentMethodId,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record RiderDefaultPaymentMethodChangedDomainEvent(
    Guid RiderId,
    Guid PaymentMethodId,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record RiderRatingRecordedDomainEvent(
    Guid RiderId,
    Guid RideId,
    int Stars,
    DateTimeOffset OccurredOn) : IDomainEvent;
