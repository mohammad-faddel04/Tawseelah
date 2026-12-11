using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rides.Commands.StartRide;

internal sealed class StartRideCommandHandler : ICommandHandler<StartRideCommand>
{
    private readonly IRideRepository _rideRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public StartRideCommandHandler(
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

    public async Task<Result> Handle(StartRideCommand request, CancellationToken cancellationToken)
    {
        var driverId = _currentUserService.UserId;
        if (driverId is null)
        {
            return Result.Failure(
                "An authenticated driver is required.",
                ResultErrorType.Unauthorized);
        }

        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);
        if (ride is null)
            return Result.Failure("Ride not found.", ResultErrorType.NotFound);

        var driver = await _driverRepository.GetByIdAsync(driverId.Value, cancellationToken);
        if (driver is null)
            return Result.Failure("Driver not found.", ResultErrorType.NotFound);

        var driverValidation = driver.ValidateCanStartTrip();
        if (driverValidation.IsFailure)
            return driverValidation;

        var timestamp = _timeProvider.GetUtcNow();
        var startResult = ride.StartRide(driver.Id, timestamp);
        if (startResult.IsFailure)
            return startResult;

        var driverResult = driver.SetOnTrip(timestamp);
        if (driverResult.IsFailure)
            return driverResult;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
