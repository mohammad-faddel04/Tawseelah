using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Payment.Command.CapturePayment;
using Tawseelah.Application.Features.Payment.Queries.DTOs;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.UnitTests;

public sealed class PaymentCaptureHandlerTests
{
    [Fact]
    public async Task Declined_capture_preserves_reason_and_does_not_credit_driver()
    {
        const string failureReason = "issuer declined transaction";
        var (handler, ride, payment, driver, unitOfWork) = CreateHandler(
            new PaymentGatewayResult(false, null, failureReason));

        var result = await handler.Handle(new CapturePaymentCommand(ride.Id), CancellationToken.None);

        Assert.True(result.IsSuccess, result.Error);
        Assert.Equal(PaymentStatus.Failed, payment.Status);
        Assert.Equal(0m, driver.EarningsBalance.Amount);
        Assert.Contains(payment.DomainEvents, domainEvent =>
            domainEvent is Tawseelah.Domain.Events.PaymentFailedDomainEvent failed &&
            failed.FailureReason == failureReason);
        unitOfWork.Verify(unit => unit.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Gateway_success_without_reference_does_not_change_payment_or_credit_earnings()
    {
        var (handler, ride, payment, driver, unitOfWork) = CreateHandler(
            new PaymentGatewayResult(true, null, null));

        var result = await handler.Handle(new CapturePaymentCommand(ride.Id), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(0m, driver.EarningsBalance.Amount);
        unitOfWork.Verify(unit => unit.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Successful_capture_credits_driver_and_saves_payment_and_earnings_together()
    {
        var (handler, ride, payment, driver, unitOfWork) = CreateHandler(
            new PaymentGatewayResult(true, "provider-ref", null));

        var result = await handler.Handle(new CapturePaymentCommand(ride.Id), CancellationToken.None);

        Assert.True(result.IsSuccess, result.Error);
        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
        Assert.Equal(ride.Fare.Amount, driver.EarningsBalance.Amount);
        Assert.Equal(PaymentStatus.Succeeded, result.Value.Status);
        unitOfWork.Verify(unit => unit.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static (
        CapturePaymentCommandHandler Handler,
        Ride Ride,
        Payment Payment,
        Driver Driver,
        Mock<IUnitOfWork> UnitOfWork) CreateHandler(PaymentGatewayResult gatewayResult)
    {
        var riderId = Guid.NewGuid();
        var ride = ApplicationTestData.CreateCompletedRide(riderId);
        var driver = ApplicationTestData.CreateDriver(ride.DriverId);
        var payment = Payment.Create(
            ride.Id,
            riderId,
            ride.Fare,
            "capture-key",
            ApplicationTestData.Start).Value;
        var paymentRepository = new Mock<IPaymentRepository>();
        paymentRepository.Setup(repository => repository.GetByRideIdAsync(
                ride.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(payment);
        var rideRepository = new Mock<IRideRepository>();
        rideRepository.Setup(repository => repository.GetByIdAsync(
                ride.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ride);
        var driverRepository = new Mock<IDriverRepository>();
        driverRepository.Setup(repository => repository.GetByIdAsync(
                ride.DriverId!.Value,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(driver);
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(riderId);
        currentUser.Setup(service => service.IsInRole("Admin")).Returns(false);
        var gateway = new Mock<IPaymentGateway>();
        gateway.Setup(service => service.CaptureAsync(
                ride.Id,
                ride.Fare,
                payment.IdempotencyKey,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(gatewayResult);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(service => service.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var handler = new CapturePaymentCommandHandler(
            paymentRepository.Object,
            rideRepository.Object,
            driverRepository.Object,
            currentUser.Object,
            gateway.Object,
            TimeProvider.System,
            unitOfWork.Object,
            NullLogger<CapturePaymentCommandHandler>.Instance);

        return (handler, ride, payment, driver, unitOfWork);
    }
}
