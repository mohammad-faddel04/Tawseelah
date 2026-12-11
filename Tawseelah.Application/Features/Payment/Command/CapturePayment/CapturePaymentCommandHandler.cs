using Microsoft.Extensions.Logging;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Payment.Queries.DTOs;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Payment.Command.CapturePayment;

internal sealed class CapturePaymentCommandHandler
    : ICommandHandler<CapturePaymentCommand, PaymentResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IRideRepository _rideRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IPaymentGateway _paymentGateway;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CapturePaymentCommandHandler> _logger;

    public CapturePaymentCommandHandler(
        IPaymentRepository paymentRepository,
        IRideRepository rideRepository,
        IDriverRepository driverRepository,
        ICurrentUserService currentUserService,
        IPaymentGateway paymentGateway,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork,
        ILogger<CapturePaymentCommandHandler> logger)
    {
        _paymentRepository = paymentRepository;
        _rideRepository = rideRepository;
        _driverRepository = driverRepository;
        _currentUserService = currentUserService;
        _paymentGateway = paymentGateway;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<PaymentResponse>> Handle(
        CapturePaymentCommand request,
        CancellationToken cancellationToken)
    {
        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);
        if (ride is null)
        {
            return Result.Failure<PaymentResponse>(
                "Ride not found.",
                ResultErrorType.NotFound);
        }

        if (!_currentUserService.IsInRole("Admin") &&
            ride.RiderId != _currentUserService.UserId)
        {
            return Result.Failure<PaymentResponse>(
                "You are not allowed to capture payment for this ride.",
                ResultErrorType.Forbidden);
        }

        var payment = await _paymentRepository.GetByRideIdAsync(
            request.RideId,
            cancellationToken);
        if (payment is null)
            return Result.Failure<PaymentResponse>(
                "Payment not found for ride.",
                ResultErrorType.NotFound);

        if (payment.Status != PaymentStatus.Pending)
            return Result.Failure<PaymentResponse>(
                "Only pending payments can be captured.",
                ResultErrorType.Conflict);

        if (ride.Status != RideStatus.Completed || ride.DriverId is null)
        {
            return Result.Failure<PaymentResponse>(
                "Payment capture requires a completed ride with an assigned driver.",
                ResultErrorType.Conflict);
        }

        var driver = await _driverRepository.GetByIdAsync(ride.DriverId.Value, cancellationToken);
        if (driver is null)
        {
            return Result.Failure<PaymentResponse>(
                "Assigned driver not found.",
                ResultErrorType.NotFound);
        }

        var gatewayResult = await _paymentGateway.CaptureAsync(
            payment.RideId,
            payment.Amount,
            payment.IdempotencyKey,
            cancellationToken);

        var now = _timeProvider.GetUtcNow();

        if (gatewayResult.Succeeded)
        {
            if (string.IsNullOrWhiteSpace(gatewayResult.ProviderReference))
            {
                return Result.Failure<PaymentResponse>(
                    "Payment gateway succeeded without returning a provider reference.");
            }

            var result = payment.Succeed(gatewayResult.ProviderReference, now);
            if (result.IsFailure)
                return Result.Failure<PaymentResponse>(result.Error);

            var earningsResult = driver.AddEarnings(ride.Fare, now);
            if (earningsResult.IsFailure)
                return Result.Failure<PaymentResponse>(earningsResult.Error);
        }
        else
        {
            var failureReason = string.IsNullOrWhiteSpace(gatewayResult.Error)
                ? "The payment gateway declined the capture without providing a reason."
                : gatewayResult.Error;

            _logger.LogWarning(
                "Payment capture failed for Ride {RideId}, Payment {PaymentId}. Gateway reason: {FailureReason}",
                payment.RideId,
                payment.Id,
                failureReason);

            var result = payment.Fail(now, failureReason);
            if (result.IsFailure)
                return Result.Failure<PaymentResponse>(result.Error);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(PaymentResponseMapper.Map(payment));
    }
}
