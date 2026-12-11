using System;
using System.Collections.Generic;
using System.Linq;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Entities;

public sealed class Ride : AggregateRoot
{
    private readonly List<RideRating> _ratings = new();

    public Guid Id { get; private set; }
    public Guid RiderId { get; private set; }
    public Guid RequestedCategoryId { get; private set; }
    public Guid? DriverId { get; private set; }
    public Guid? VehicleId { get; private set; }
    public string PickupLocation { get; private set; } = null!;
    public string DropoffLocation { get; private set; } = null!;
    public Location PickupCoordinates { get; private set; } = null!;
    public Location DropoffCoordinates { get; private set; } = null!;
    public Money Fare { get; private set; } = null!;
    public RideStatus Status { get; private set; }
    public CancellationReason? LastCancellationReason { get; private set; }
    public int Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? AcceptedAt { get; private set; }
    public DateTimeOffset? DriverArrivedAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public bool IsActive => Status is RideStatus.Requested or RideStatus.Accepted
        or RideStatus.DriverArrived or RideStatus.InProgress;

    public IReadOnlyCollection<RideRating> Ratings => _ratings.AsReadOnly();

    private Ride()
    {
    }

    private Ride(
        Guid riderId,
        Guid requestedCategoryId,
        string pickupLocation,
        string dropoffLocation,
        Location pickupCoordinates,
        Location dropoffCoordinates,
        Money fare,
        DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        RiderId = riderId;
        RequestedCategoryId = requestedCategoryId;
        PickupLocation = pickupLocation;
        DropoffLocation = dropoffLocation;
        PickupCoordinates = pickupCoordinates;
        DropoffCoordinates = dropoffCoordinates;
        Fare = fare;
        Status = RideStatus.Requested;
        CreatedAt = createdAt;

        AddDomainEvent(new RideRequestedDomainEvent(Id, RiderId, createdAt));
    }

    public static Result<Ride> Create(
        Guid riderId,
        Guid requestedCategoryId,
        string pickupLocation,
        string dropoffLocation,
        Location pickupCoordinates,
        Location dropoffCoordinates,
        Money fare,
        DateTimeOffset createdAt)
    {
        ArgumentNullException.ThrowIfNull(pickupCoordinates);
        ArgumentNullException.ThrowIfNull(dropoffCoordinates);
        ArgumentNullException.ThrowIfNull(fare);

        if (riderId == Guid.Empty)
            return Result.Failure<Ride>("Rider ID cannot be empty.");

        if (requestedCategoryId == Guid.Empty)
            return Result.Failure<Ride>("Vehicle category ID cannot be empty.");

        if (string.IsNullOrWhiteSpace(pickupLocation))
            return Result.Failure<Ride>("Pickup location cannot be empty.");

        if (string.IsNullOrWhiteSpace(dropoffLocation))
            return Result.Failure<Ride>("Dropoff location cannot be empty.");

        return Result.Success(new Ride(
            riderId,
            requestedCategoryId,
            pickupLocation,
            dropoffLocation,
            pickupCoordinates,
            dropoffCoordinates,
            fare,
            createdAt));
    }

    public Result AcceptDriver(
        Guid driverId,
        Guid vehicleId,
        Guid vehicleCategoryId,
        DateTimeOffset acceptedAt)
    {
        if (Status != RideStatus.Requested)
            return Result.Failure("This ride is no longer pending.");

        if (driverId == Guid.Empty)
            return Result.Failure("Driver ID cannot be empty.");

        if (vehicleId == Guid.Empty)
            return Result.Failure("Vehicle ID cannot be empty.");

        if (vehicleCategoryId != RequestedCategoryId)
            return Result.Failure("The driver's vehicle category does not match the requested ride category.");

        if (driverId == RiderId)
            return Result.Failure("The rider cannot be assigned as the driver.");

        if (acceptedAt < CreatedAt)
            return Result.Failure("Acceptance cannot be earlier than ride creation.");

        DriverId = driverId;
        VehicleId = vehicleId;
        Status = RideStatus.Accepted;
        AcceptedAt = acceptedAt;
        Version++; // Increment the concurrency token when a driver accepts the ride.

        AddDomainEvent(new RideAcceptedDomainEvent(Id, RiderId, driverId, acceptedAt));
        return Result.Success();
    }

    public Result MarkDriverArrived(Guid driverId, DateTimeOffset arrivedAt)
    {
        if (DriverId != driverId)
            return Result.Failure("This driver is not assigned to this ride.");

        if (Status != RideStatus.Accepted)
            return Result.Failure("Driver arrival can only be recorded for an accepted ride.");

        if (AcceptedAt.HasValue && arrivedAt < AcceptedAt.Value)
            return Result.Failure("Driver arrival cannot be earlier than ride acceptance.");

        Status = RideStatus.DriverArrived;
        DriverArrivedAt = arrivedAt;
        Version++; // Increment the concurrency token when the ride state changes.

        AddDomainEvent(new RideDriverArrivedDomainEvent(Id, RiderId, DriverId!.Value, arrivedAt));
        return Result.Success();
    }

    public Result StartRide(Guid driverId, DateTimeOffset startedAt)
    {
        if (DriverId != driverId)
            return Result.Failure("This driver is not assigned to this ride.");

        if (Status != RideStatus.DriverArrived)
            return Result.Failure("A ride can only start after the assigned driver has arrived.");

        if (DriverArrivedAt.HasValue && startedAt < DriverArrivedAt.Value)
            return Result.Failure("Ride start cannot be earlier than driver arrival.");

        Status = RideStatus.InProgress;
        StartedAt = startedAt;
        Version++; // Increment the concurrency token when the ride starts.

        AddDomainEvent(new RideStartedDomainEvent(Id, RiderId, DriverId!.Value, startedAt));
        return Result.Success();
    }

    public Result CompleteRide(Guid driverId, DateTimeOffset completedAt)
    {
        if (DriverId != driverId)
            return Result.Failure("This driver is not assigned to this ride.");

        if (Status != RideStatus.InProgress)
            return Result.Failure("Only an in-progress ride can be completed.");

        if (StartedAt.HasValue && completedAt < StartedAt.Value)
            return Result.Failure("Completion cannot be earlier than ride start.");

        Status = RideStatus.Completed;
        CompletedAt = completedAt;
        Version++; // Increment the concurrency token when the ride completes.

        AddDomainEvent(new RideCompletedDomainEvent(Id, RiderId, DriverId!.Value, Fare, completedAt));
        return Result.Success();
    }

    public Result<bool> CancelRide(
        CancellationReason reason,
        Guid? actorId,
        DateTimeOffset cancelledAt)
    {
        //used inside cancelation plolicy so i return true if the driver cancel the ride and not a system cancel

        if (!Enum.IsDefined(reason))
            return Result.Failure<bool>("Cancellation reason is invalid.");

        if (Status == RideStatus.Completed)
            return Result.Failure<bool>("You cannot cancel a ride that is already completed.");

        if (!IsActive)
            return Result.Failure<bool>("This ride is already canceled.");

        if (Status == RideStatus.InProgress)
            return Result.Failure<bool>("An in-progress ride cannot be cancelled.");

        if (reason == CancellationReason.NoShow)
            return Result.Failure<bool>("Use the cancellation policy to record a rider no-show.");

        var isSystemCancellation = reason == CancellationReason.SystemCancelled;
        if (isSystemCancellation)
        {
            if (actorId.HasValue)
                return Result.Failure<bool>("System cancellations cannot specify a rider or driver.");
        }
        else if (!actorId.HasValue)
        {
            return Result.Failure<bool>("A rider or driver actor is required.");
        }

        var byRider = actorId == RiderId;
        var byDriver = DriverId.HasValue && actorId == DriverId.Value;
        if (!isSystemCancellation && !byRider && !byDriver)
            return Result.Failure<bool>("Only a ride participant can cancel this ride.");

        if (reason == CancellationReason.RiderCancelled && !byRider)
            return Result.Failure<bool>("A driver cannot use the rider cancellation reason.");

        if (reason == CancellationReason.DriverCancelled && !byDriver)
            return Result.Failure<bool>("Only an assigned driver can cancel a ride as the driver.");

        var lastRelevantTime = DriverArrivedAt ?? AcceptedAt ?? CreatedAt;
        if (cancelledAt < lastRelevantTime)
            return Result.Failure<bool>("Cancellation cannot be earlier than the current ride stage.");

        Status = reason == CancellationReason.SystemCancelled
            ? RideStatus.CancelledBySystem
            : byRider ? RideStatus.CancelledByRider : RideStatus.CancelledByDriver;
        LastCancellationReason = reason;
        CancelledAt = cancelledAt;
        Version++; // Increment the concurrency token when the ride is cancelled.

        AddDomainEvent(new RideCancelledDomainEvent(Id, RiderId, DriverId, reason, cancelledAt));
        return Result.Success(byDriver && !isSystemCancellation);
    }

    internal Result MarkRiderNoShow(Guid driverId, DateTimeOffset noShowAt)
    {
        if (DriverId != driverId)
            return Result.Failure("This driver is not assigned to this ride.");

        if (Status != RideStatus.DriverArrived || !DriverArrivedAt.HasValue)
            return Result.Failure("A rider can only be marked as a no-show after the driver arrives.");

        if (noShowAt < DriverArrivedAt.Value)
            return Result.Failure("No-show time cannot be earlier than driver arrival.");

        Status = RideStatus.NoShow;
        LastCancellationReason = CancellationReason.NoShow;
        CancelledAt = noShowAt;
        Version++; // Increment the concurrency token when the ride is marked as a no-show.

        AddDomainEvent(new RideCancelledDomainEvent(Id, RiderId, DriverId, CancellationReason.NoShow, noShowAt));
        return Result.Success();
    }

    public Result<Guid> GetRatingTarget(Guid raterId, int stars)
    {
        return ValidateRating(raterId, stars);
    }

    public Result<RideRating> AddRating(Guid raterId, int stars, DateTimeOffset ratedAt)
    {
        var targetResult = ValidateRating(raterId, stars);
        if (targetResult.IsFailure)
            return Result.Failure<RideRating>(targetResult.Error);

        var ratedUserId = targetResult.Value;
        var rating = new RideRating(Id, raterId, ratedUserId, stars, ratedAt);
        _ratings.Add(rating);
        Version++; // Increment the concurrency token when a rating is added to the ride.

        AddDomainEvent(new RideRatedDomainEvent(Id, raterId, ratedUserId, stars, ratedAt));
        return Result.Success(rating);
    }

    private Result<Guid> ValidateRating(Guid raterId, int stars)
    {
        if (Status != RideStatus.Completed)
            return Result.Failure<Guid>("Only a completed ride can be rated.");

        if (raterId == Guid.Empty)
            return Result.Failure<Guid>("Rater ID cannot be empty.");

        Guid ratedUserId;
        if (raterId == RiderId && DriverId.HasValue)
            ratedUserId = DriverId.Value;
        else if (DriverId.HasValue && raterId == DriverId.Value)
            ratedUserId = RiderId;
        else
            return Result.Failure<Guid>("Only the rider or assigned driver can rate this ride.");

        if (_ratings.Any(rating => rating.RaterId == raterId))
            return Result.Failure<Guid>("This participant has already rated this ride.");

        if (stars is < 1 or > 5)
            return Result.Failure<Guid>("Rating must be between 1 and 5.");

        return Result.Success(ratedUserId);
    }
}
