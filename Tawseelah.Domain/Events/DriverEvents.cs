using System;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Events;

public record DriverRegisteredDomainEvent(Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverWentOnlineDomainEvent(Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverWentOfflineDomainEvent(Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverLocationUpdatedDomainEvent(Guid DriverId, Location NewLocation, DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverSuspendedDomainEvent(Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverRideMetricsUpdatedDomainEvent(
    Guid DriverId,
    int TotalAcceptedRides,
    int TotalDeclinedRides,
    int TotalCanceledRides,
    DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverComplianceDocumentsUpdatedDomainEvent(
    Guid DriverId,
    DateTimeOffset LicenseExpiryDate,
    DateTimeOffset InsuranceExpiryDate,
    DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverPhoneNumberUpdatedDomainEvent(
    Guid DriverId,
    DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverVehicleChangedDomainEvent(
    Guid DriverId,
    Guid PreviousVehicleId,
    Guid NewVehicleId,
    DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverBecameBusyDomainEvent(Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverStartedTripDomainEvent(Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverAvailableAfterTripDomainEvent(Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverAvailableAfterCancellationDomainEvent(Guid DriverId, DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverRatingRecordedDomainEvent(
    Guid DriverId,
    Guid RideId,
    int Stars,
    DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverEarningsAddedDomainEvent(
    Guid DriverId,
    Money Amount,
    Money NewBalance,
    DateTimeOffset OccurredOn) : IDomainEvent
{
}

public record DriverEarningsCashedOutDomainEvent(
    Guid DriverId,
    Money Amount,
    Money NewBalance,
    DateTimeOffset OccurredOn) : IDomainEvent
{
}