using System;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Events;

public record RideRequestedDomainEvent(Guid RideId, Guid RiderId, DateTimeOffset OccurredOn) : IDomainEvent;

public record RideAcceptedDomainEvent(Guid RideId, Guid RiderId, Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent;

public record RideDriverArrivedDomainEvent(Guid RideId, Guid RiderId, Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent;

public record RideStartedDomainEvent(Guid RideId, Guid RiderId, Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent;

public record RideCompletedDomainEvent(Guid RideId, Guid RiderId, Guid DriverId, Money FinalFare, DateTimeOffset OccurredOn) : IDomainEvent;

public record RideCancelledDomainEvent(Guid RideId, Guid RiderId, Guid? DriverId, CancellationReason Reason, DateTimeOffset OccurredOn) : IDomainEvent;

public record RideRatedDomainEvent(Guid RideId, Guid RaterId, Guid RatedUserId, int Stars, DateTimeOffset OccurredOn) : IDomainEvent;