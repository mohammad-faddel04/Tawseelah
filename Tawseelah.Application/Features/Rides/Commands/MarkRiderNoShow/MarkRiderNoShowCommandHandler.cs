using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.Services;

namespace Tawseelah.Application.Features.Rides.Commands.MarkRiderNoShow;

internal sealed class MarkRiderNoShowCommandHandler
    : ICommandHandler<MarkRiderNoShowCommand, NoShowFeeResponse>
{
    private readonly IRideRepository _rideRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly CancellationPolicy _cancellationPolicy;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public MarkRiderNoShowCommandHandler(
        IRideRepository rideRepository,
        IDriverRepository driverRepository,
        ICurrentUserService currentUserService,
        CancellationPolicy cancellationPolicy,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _rideRepository = rideRepository;
        _driverRepository = driverRepository;
        _currentUserService = currentUserService;
        _cancellationPolicy = cancellationPolicy;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<Result<NoShowFeeResponse>> Handle(
        MarkRiderNoShowCommand request,
        CancellationToken cancellationToken)
    {
        var driverId = _currentUserService.UserId;
        if (driverId is null)
        {
            return Result.Failure<NoShowFeeResponse>(
                "An authenticated driver is required.",
                ResultErrorType.Unauthorized);
        }

        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);
        if (ride is null)
            return Result.Failure<NoShowFeeResponse>("Ride not found.", ResultErrorType.NotFound);

        var driver = await _driverRepository.GetByIdAsync(driverId.Value, cancellationToken);
        if (driver is null)
            return Result.Failure<NoShowFeeResponse>("Driver not found.", ResultErrorType.NotFound);

        var driverValidation = driver.ValidateCanBecomeAvailableAfterCancellation();
        if (driverValidation.IsFailure)
            return Result.Failure<NoShowFeeResponse>(driverValidation.Error);

        var timestamp = _timeProvider.GetUtcNow();
        var cancellationResult = _cancellationPolicy.CancelAsRiderNoShow(ride, driver.Id, timestamp);
        if (cancellationResult.IsFailure)
            return Result.Failure<NoShowFeeResponse>(cancellationResult.Error);

        var driverResult = driver.SetAvailableAfterCancellation(timestamp);
        if (driverResult.IsFailure)
            return Result.Failure<NoShowFeeResponse>(driverResult.Error);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new NoShowFeeResponse(
            cancellationResult.Value.Amount,
            cancellationResult.Value.CurrencyCode));
    }
}
