using System;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Events;

public record VehicleCategoryCreatedDomainEvent(
    Guid VehicleCategoryId,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record VehicleCategoryPricingUpdatedDomainEvent(
    Guid VehicleCategoryId,
    Money BaseFare,
    Money PricePerKm,
    Money PricePerMinute,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record VehicleCategoryActivatedDomainEvent(
    Guid VehicleCategoryId,
    DateTimeOffset OccurredOn) : IDomainEvent;

public record VehicleCategoryDeactivatedDomainEvent(
    Guid VehicleCategoryId,
    DateTimeOffset OccurredOn) : IDomainEvent;
