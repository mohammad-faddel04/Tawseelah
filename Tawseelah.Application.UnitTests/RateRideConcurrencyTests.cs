using Moq;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rides.Commands.RateRide;

namespace Tawseelah.Application.UnitTests;

public sealed class RateRideConcurrencyTests
{
    [Fact]
    public async Task Rating_retries_with_fresh_aggregate_after_optimistic_conflict()
    {
        var riderId = Guid.NewGuid();
        var driverId = Guid.NewGuid();
        var rideId = Guid.NewGuid();
        var rides = new Mock<IRideRepository>();
        rides.SetupSequence(repository => repository.GetByIdWithRatingsAsync(
                rideId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ApplicationTestData.CreateCompletedRide(riderId, driverId))
            .ReturnsAsync(ApplicationTestData.CreateCompletedRide(riderId, driverId));
        var drivers = new Mock<IDriverRepository>();
        drivers.Setup(repository => repository.GetByIdAsync(
                driverId,
                It.IsAny<CancellationToken>()))
            .Returns(() => Task.FromResult<Tawseelah.Domain.Entities.Driver?>(
                ApplicationTestData.CreateDriver(driverId)));
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.SetupSequence(service => service.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OptimisticConcurrencyException(new Exception("first attempt conflict")))
            .ReturnsAsync(1);
        var handler = CreateHandler(riderId, rides.Object, drivers.Object, unitOfWork.Object);

        var result = await handler.Handle(new RateRideCommand(rideId, 5), CancellationToken.None);

        Assert.True(result.IsSuccess, result.Error);
        unitOfWork.Verify(service => service.ClearTrackedChanges(), Times.Once);
        unitOfWork.Verify(service => service.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Rating_returns_failure_after_all_concurrency_attempts_are_exhausted()
    {
        var riderId = Guid.NewGuid();
        var driverId = Guid.NewGuid();
        var rideId = Guid.NewGuid();
        var rides = new Mock<IRideRepository>();
        rides.Setup(repository => repository.GetByIdWithRatingsAsync(
                rideId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => ApplicationTestData.CreateCompletedRide(riderId, driverId));
        var drivers = new Mock<IDriverRepository>();
        drivers.Setup(repository => repository.GetByIdAsync(
                driverId,
                It.IsAny<CancellationToken>()))
            .Returns(() => Task.FromResult<Tawseelah.Domain.Entities.Driver?>(
                ApplicationTestData.CreateDriver(driverId)));
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(service => service.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OptimisticConcurrencyException(new Exception("concurrent update")));
        var handler = CreateHandler(riderId, rides.Object, drivers.Object, unitOfWork.Object);

        var result = await handler.Handle(new RateRideCommand(rideId, 5), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Contains("changed while rating", result.Error);
        unitOfWork.Verify(service => service.ClearTrackedChanges(), Times.Exactly(3));
        unitOfWork.Verify(service => service.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(3));
    }

    private static RateRideCommandHandler CreateHandler(
        Guid riderId,
        IRideRepository rides,
        IDriverRepository drivers,
        IUnitOfWork unitOfWork)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(riderId);
        return new RateRideCommandHandler(
            rides,
            Mock.Of<IRiderRepository>(),
            drivers,
            currentUser.Object,
            unitOfWork,
            TimeProvider.System);
    }
}
