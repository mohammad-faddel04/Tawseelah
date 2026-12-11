using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using PaymentEntity = Tawseelah.Domain.Entities.Payment;

namespace Tawseelah.Application.Features.Payment.Command.CreatePayment;

internal sealed class CreatePaymentCommandHandler
    : ICommandHandler<CreatePaymentCommand, Guid>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IRideRepository _rideRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentCommandHandler(
        IPaymentRepository paymentRepository,
        IRideRepository rideRepository,
        ICurrentUserService currentUserService,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _rideRepository = rideRepository;
        _currentUserService = currentUserService;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreatePaymentCommand request,
        CancellationToken cancellationToken)
    {
        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);
        if (ride is null)
        {
            return Result.Failure<Guid>(
                "Ride not found.",
                ResultErrorType.NotFound);
        }

        if (!_currentUserService.IsInRole("Admin") &&
            ride.RiderId != _currentUserService.UserId)
        {
            return Result.Failure<Guid>(
                "You are not allowed to create a payment for this ride.",
                ResultErrorType.Forbidden);
        }

        var existingByKey = await _paymentRepository.GetByIdempotencyKeyAsync(
            request.IdempotencyKey,
            cancellationToken);
        if (existingByKey is not null)
        {
            return existingByKey.RideId == request.RideId
                ? Result.Success(existingByKey.Id)
                : Result.Failure<Guid>(
                    "The idempotency key has already been used for another ride.",
                    ResultErrorType.Conflict);
        }

        if (ride.Status != Tawseelah.Domain.Enums.RideStatus.Completed)
        {
            return Result.Failure<Guid>(
                "Payment can only be created for a completed ride.",
                ResultErrorType.Conflict);
        }

        var existingByRide = await _paymentRepository.GetByRideIdAsync(
            request.RideId,
            cancellationToken);
        if (existingByRide is not null)
        {
            return Result.Failure<Guid>(
                "A payment already exists for this ride.",
                ResultErrorType.Conflict);
        }

        var paymentResult = PaymentEntity.Create(
            ride.Id,
            ride.RiderId,
            ride.Fare,
            request.IdempotencyKey,
            _timeProvider.GetUtcNow());
        if (paymentResult.IsFailure)
            return Result.Failure<Guid>(paymentResult.Error);

        await _paymentRepository.AddAsync(paymentResult.Value, cancellationToken);
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicatePaymentIdempotencyKeyException)
        {
            _unitOfWork.ClearTrackedChanges();
            var concurrentPayment = await _paymentRepository.GetByIdempotencyKeyAsync(
                request.IdempotencyKey,
                cancellationToken);

            if (concurrentPayment?.RideId == request.RideId)
                return Result.Success(concurrentPayment.Id);

            return Result.Failure<Guid>(
                "The idempotency key has already been used.",
                ResultErrorType.Conflict);
        }
        catch (PaymentRideConflictException)
        {
            _unitOfWork.ClearTrackedChanges();
            var concurrentPayment = await _paymentRepository.GetByRideIdAsync(
                request.RideId,
                cancellationToken);

            if (concurrentPayment?.IdempotencyKey == request.IdempotencyKey)
                return Result.Success(concurrentPayment.Id);

            return Result.Failure<Guid>(
                "A payment already exists for this ride.",
                ResultErrorType.Conflict);
        }

        return Result.Success(paymentResult.Value.Id);
    }
}
