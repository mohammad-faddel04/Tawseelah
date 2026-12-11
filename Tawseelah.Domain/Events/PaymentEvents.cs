using System;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Events;

public record PaymentCreatedDomainEvent(
    Guid PaymentId,
    Guid RideId,
    Guid RiderId,
    Money Amount,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record PaymentSucceededDomainEvent(
    Guid PaymentId,
    string ProviderReference,
    Money Amount,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record PaymentFailedDomainEvent(
    Guid PaymentId,
    Money Amount,
    string FailureReason,
    DateTimeOffset OccurredOn) : IDomainEvent;
