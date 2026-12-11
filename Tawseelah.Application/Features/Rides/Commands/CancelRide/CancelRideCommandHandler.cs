using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using DriverEntity = Tawseelah.Domain.Entities.Driver;

namespace Tawseelah.Application.Features.Rides.Commands.CancelRide;

internal sealed class CancelRideCommandHandler : ICommandHandler<CancelRideCommand>
{
    private readonly IRideRepository _rideRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public CancelRideCommandHandler(
        IRideRepository rideRepository,
        IDriverRepository driverRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _rideRepository = rideRepository;
        _driverRepository = driverRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<Result> Handle(CancelRideCommand request, CancellationToken cancellationToken)
    {
        var actorId = _currentUserService.UserId;
        if (actorId is null)
        {
            return Result.Failure(
                "An authenticated user is required.",
                ResultErrorType.Unauthorized);
        }

        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);
        if (ride is null)
            return Result.Failure("Ride not found.", ResultErrorType.NotFound);

        DriverEntity? assignedDriver = null;
        if (ride.DriverId is Guid assignedDriverId)
        {
            assignedDriver = await _driverRepository.GetByIdAsync(assignedDriverId, cancellationToken);
            if (assignedDriver is null)
                return Result.Failure(
                    "The assigned driver profile was not found.",
                    ResultErrorType.NotFound);

            var driverValidation = assignedDriver.ValidateCanBecomeAvailableAfterCancellation();
            if (driverValidation.IsFailure)
                return driverValidation;
        }

        var timestamp = _timeProvider.GetUtcNow();
        var cancellationResult = ride.CancelRide(request.Reason, actorId, timestamp);
        if (cancellationResult.IsFailure)
            return Result.Failure(cancellationResult.Error);

        if (assignedDriver is not null)
        {
            var driverResult = assignedDriver.SetAvailableAfterCancellation(timestamp);
            if (driverResult.IsFailure)
                return driverResult;

            if (cancellationResult.Value)
            {
                driverResult = assignedDriver.RecordRideCanceled(timestamp);
                if (driverResult.IsFailure)
                    return driverResult;
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
