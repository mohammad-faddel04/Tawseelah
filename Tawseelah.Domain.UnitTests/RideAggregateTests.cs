using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.Services;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.UnitTests;

public sealed class RideAggregateTests
{
    [Fact]
    public void Ride_follows_lifecycle_and_raises_events_in_transition_order()
    {
        var ride = DomainTestData.CreateRide();
        Assert.Equal(new[] { typeof(RideRequestedDomainEvent) }, EventTypes(ride));

        DomainTestData.AssertSuccess(ride.AcceptDriver(
            DomainTestData.DriverId,
            DomainTestData.VehicleId,
            DomainTestData.CategoryId,
            DomainTestData.Start.AddMinutes(1)));
        DomainTestData.AssertSuccess(ride.MarkDriverArrived(
            DomainTestData.DriverId,
            DomainTestData.Start.AddMinutes(2)));
        DomainTestData.AssertSuccess(ride.StartRide(
            DomainTestData.DriverId,
            DomainTestData.Start.AddMinutes(3)));
        DomainTestData.AssertSuccess(ride.CompleteRide(
            DomainTestData.DriverId,
            DomainTestData.Start.AddMinutes(4)));

        Assert.Equal(RideStatus.Completed, ride.Status);
        Assert.Equal(
            new[]
            {
                typeof(RideRequestedDomainEvent),
                typeof(RideAcceptedDomainEvent),
                typeof(RideDriverArrivedDomainEvent),
                typeof(RideStartedDomainEvent),
                typeof(RideCompletedDomainEvent)
            },
            EventTypes(ride));
        Assert.Equal(4, ride.Version);
    }

    [Fact]
    public void Invalid_transitions_and_wrong_driver_do_not_mutate_ride()
    {
        var ride = DomainTestData.CreateRide();

        Assert.True(ride.StartRide(DomainTestData.DriverId, DomainTestData.Start).IsFailure);
        Assert.True(ride.MarkDriverArrived(Guid.NewGuid(), DomainTestData.Start).IsFailure);
        Assert.True(ride.AcceptDriver(
            DomainTestData.DriverId,
            DomainTestData.VehicleId,
            Guid.NewGuid(),
            DomainTestData.Start.AddMinutes(1)).IsFailure);

        Assert.Equal(RideStatus.Requested, ride.Status);
        Assert.Null(ride.DriverId);
        Assert.Equal(0, ride.Version);
        Assert.Single(ride.DomainEvents);
    }

    [Fact]
    public void Rider_cancellation_is_limited_to_participants_and_raises_event()
    {
        var ride = DomainTestData.CreateRide();
        DomainTestData.AssertSuccess(ride.AcceptDriver(
            DomainTestData.DriverId,
            DomainTestData.VehicleId,
            DomainTestData.CategoryId,
            DomainTestData.Start.AddMinutes(1)));

        Assert.True(ride.CancelRide(
            CancellationReason.DriverCancelled,
            DomainTestData.RiderId,
            DomainTestData.Start.AddMinutes(2)).IsFailure);

        var cancellation = ride.CancelRide(
            CancellationReason.RiderCancelled,
            DomainTestData.RiderId,
            DomainTestData.Start.AddMinutes(2));

        Assert.True(cancellation.IsSuccess);
        Assert.False(cancellation.Value);
        Assert.Equal(RideStatus.CancelledByRider, ride.Status);
        Assert.IsType<RideCancelledDomainEvent>(ride.DomainEvents.Last());
    }

    [Fact]
    public void No_show_requires_the_configured_driver_wait_and_raises_cancellation_event()
    {
        var ride = DomainTestData.CreateRide();
        DomainTestData.AssertSuccess(ride.AcceptDriver(
            DomainTestData.DriverId,
            DomainTestData.VehicleId,
            DomainTestData.CategoryId,
            DomainTestData.Start.AddMinutes(1)));
        DomainTestData.AssertSuccess(ride.MarkDriverArrived(
            DomainTestData.DriverId,
            DomainTestData.Start.AddMinutes(2)));
        var policy = new CancellationPolicy(Money.Create(2m).Value, TimeSpan.FromMinutes(5));

        Assert.True(policy.CancelAsRiderNoShow(
            ride,
            DomainTestData.DriverId,
            DomainTestData.Start.AddMinutes(6)).IsFailure);

        var result = policy.CancelAsRiderNoShow(
            ride,
            DomainTestData.DriverId,
            DomainTestData.Start.AddMinutes(7));

        Assert.True(result.IsSuccess);
        Assert.Equal(2m, result.Value.Amount);
        Assert.Equal(RideStatus.NoShow, ride.Status);
        var noShowEvent = Assert.IsType<RideCancelledDomainEvent>(ride.DomainEvents.Last());
        Assert.Equal(CancellationReason.NoShow, noShowEvent.Reason);
    }

    [Fact]
    public void Completed_ride_allows_each_participant_to_rate_once()
    {
        var ride = DomainTestData.CreateCompletedRide();

        var riderRating = ride.AddRating(
            DomainTestData.RiderId,
            5,
            DomainTestData.Start.AddMinutes(5));
        var driverRating = ride.AddRating(
            DomainTestData.DriverId,
            4,
            DomainTestData.Start.AddMinutes(6));
        var duplicate = ride.AddRating(
            DomainTestData.RiderId,
            3,
            DomainTestData.Start.AddMinutes(7));

        Assert.True(riderRating.IsSuccess);
        Assert.Equal(DomainTestData.DriverId, riderRating.Value.RatedUserId);
        Assert.True(driverRating.IsSuccess);
        Assert.Equal(DomainTestData.RiderId, driverRating.Value.RatedUserId);
        Assert.True(duplicate.IsFailure);
        Assert.Equal(2, ride.Ratings.Count);
        Assert.Equal(6, ride.Version);
        Assert.Equal(2, ride.DomainEvents.OfType<RideRatedDomainEvent>().Count());
    }

    private static Type[] EventTypes(Ride ride) =>
        ride.DomainEvents.Select(domainEvent => domainEvent.GetType()).ToArray();
}
