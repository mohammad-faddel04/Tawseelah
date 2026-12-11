using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.EventHandlers;
using Tawseelah.Application.Features.Payment.EventHandlers;
using Tawseelah.Application.Features.Rides.EventHandlers;
using Tawseelah.Application.Features.Rides.Events;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.UnitTests;

public sealed class DomainEventHandlerTests
{
    [Fact]
    public async Task Driver_location_event_updates_cache_and_publishes_for_active_ride()
    {
        var driverId = Guid.NewGuid();
        var ride = ApplicationTestData.CreateCompletedRide(driverId: driverId);
        var location = Location.Create(31.95, 35.91).Value;
        var cache = new Mock<IDriverLocationCache>();
        var rides = new Mock<IRideRepository>();
        var publisher = new Mock<IRideUpdatesPublisher>();
        var handler = new DriverLocationUpdatedDomainEventHandler(
            cache.Object,
            rides.Object,
            publisher.Object,
            Mock.Of<ILogger<DriverLocationUpdatedDomainEventHandler>>());
        rides.Setup(repository => repository.GetActiveRideByDriverIdAsync(
                driverId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ride);

        await handler.Handle(
            new DomainEventNotification<DriverLocationUpdatedDomainEvent>(
                new DriverLocationUpdatedDomainEvent(driverId, location, ApplicationTestData.Start)),
            CancellationToken.None);

        cache.Verify(service => service.UpsertLocationAsync(
            driverId,
            location,
            ApplicationTestData.Start,
            It.IsAny<CancellationToken>()), Times.Once);
        publisher.Verify(service => service.PublishDriverLocationAsync(
            ride.Id,
            driverId,
            location,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Driver_offline_and_suspended_events_evict_location(bool suspended)
    {
        var driverId = Guid.NewGuid();
        var cache = new Mock<IDriverLocationCache>();
        var logger = Mock.Of<ILogger<DriverWentOfflineDomainEventHandler>>();

        if (suspended)
        {
            var handler = new DriverSuspendedDomainEventHandler(
                cache.Object,
                Mock.Of<ILogger<DriverSuspendedDomainEventHandler>>());
            await handler.Handle(
                new DomainEventNotification<DriverSuspendedDomainEvent>(
                    new DriverSuspendedDomainEvent(driverId, ApplicationTestData.Start)),
                CancellationToken.None);
        }
        else
        {
            var handler = new DriverWentOfflineDomainEventHandler(cache.Object, logger);
            await handler.Handle(
                new DomainEventNotification<DriverWentOfflineDomainEvent>(
                    new DriverWentOfflineDomainEvent(driverId, ApplicationTestData.Start)),
                CancellationToken.None);
        }

        cache.Verify(service => service.RemoveLocationAsync(
            driverId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Ride_rated_event_publishes_stars_in_ride_update()
    {
        var ride = ApplicationTestData.CreateCompletedRide();
        var publisher = new Mock<IRideUpdatesPublisher>();
        var handler = new RideRatedDomainEventHandler(
            Mock.Of<IRideRepository>(repository =>
                repository.GetByIdAsync(ride.Id, It.IsAny<CancellationToken>()) == Task.FromResult(ride)),
            publisher.Object,
            Mock.Of<ILogger<RideRatedDomainEventHandler>>());
        var ratedEvent = new RideRatedDomainEvent(
            ride.Id,
            ride.RiderId,
            ride.DriverId!.Value,
            5,
            ApplicationTestData.Start.AddMinutes(5));

        await handler.Handle(
            new DomainEventNotification<RideRatedDomainEvent>(ratedEvent),
            CancellationToken.None);

        publisher.Verify(service => service.PublishRideUpdateAsync(
            It.Is<RideUpdate>(update =>
                update.RideId == ride.Id &&
                update.Status == "Completed" &&
                update.RatingStars == 5),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Payment_failure_log_contains_gateway_reason()
    {
        const string reason = "issuer declined transaction";
        var logger = new Mock<ILogger<PaymentFailedDomainEventHandler>>();
        var handler = new PaymentFailedDomainEventHandler(logger.Object);
        var failedEvent = new PaymentFailedDomainEvent(
            Guid.NewGuid(),
            Money.Create(3m).Value,
            reason,
            ApplicationTestData.Start);

        await handler.Handle(
            new DomainEventNotification<PaymentFailedDomainEvent>(failedEvent),
            CancellationToken.None);

        logger.Verify(log => log.Log(
            LogLevel.Warning,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((state, _) => state.ToString()!.Contains(reason)),
            It.IsAny<Exception?>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Ride_requested_publishes_an_offer_only_to_eligible_nearby_drivers()
    {
        var ride = Tawseelah.Domain.Entities.Ride.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Pickup",
            "Dropoff",
            Location.Create(31.95, 35.91).Value,
            Location.Create(31.96, 35.92).Value,
            Money.Create(5m).Value,
            ApplicationTestData.Start).Value;
        var driverId = Guid.NewGuid();
        var cache = new Mock<IDriverLocationCache>();
        var driverReadPort = new Mock<IDriverReadPort>();
        var publisher = new Mock<IRideUpdatesPublisher>();
        var rideRepository = new Mock<IRideRepository>();
        var handler = new RideRequestedDomainEventHandler(
            rideRepository.Object,
            cache.Object,
            driverReadPort.Object,
            publisher.Object,
            Mock.Of<ILogger<RideRequestedDomainEventHandler>>());
        cache.Setup(service => service.GetNearbyActiveDriversAsync(
                ride.PickupCoordinates,
                It.IsAny<double>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new NearbyDriver(driverId, 0.4) });
        driverReadPort.Setup(port => port.GetEligibleDriverIdsAsync(
                It.IsAny<IReadOnlyCollection<Guid>>(),
                ride.RequestedCategoryId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { driverId });
        rideRepository.Setup(repository => repository.GetByIdAsync(
                ride.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ride);

        await handler.Handle(
            new DomainEventNotification<RideRequestedDomainEvent>(
                new RideRequestedDomainEvent(ride.Id, ride.RiderId, ApplicationTestData.Start)),
            CancellationToken.None);

        publisher.Verify(service => service.PublishRideUpdateAsync(
            It.Is<RideUpdate>(update => update.Status == "Requested"),
            It.IsAny<CancellationToken>()), Times.Once);
        publisher.Verify(service => service.PublishOfferAsync(
            driverId,
            It.Is<RideOffer>(offer => offer.RideId == ride.Id),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
