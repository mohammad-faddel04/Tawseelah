using System;

namespace Tawseelah.Domain.Events;

public record VehicleCreatedDomainEvent(
    Guid VehicleId,
    Guid VehicleCategoryId,
    DateTimeOffset OccurredOn) : IDomainEvent;
