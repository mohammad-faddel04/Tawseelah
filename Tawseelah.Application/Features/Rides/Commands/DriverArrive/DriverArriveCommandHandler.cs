using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rides.Commands.DriverArrive;
internal sealed class DriverArriveCommandHandler : ICommandHandler<DriverArriveCommand>
{
    private readonly IRideRepository _rideRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public DriverArriveCommandHandler(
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

    public async Task<Result> Handle(DriverArriveCommand request, CancellationToken cancellationToken)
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
        {
            return Result.Failure("Ride not found.", ResultErrorType.NotFound);
        }
        var driver = await _driverRepository.GetByIdAsync(driverId.Value, cancellationToken);
        if (driver is null)
            return Result.Failure("Driver not found.", ResultErrorType.NotFound);

        var driverValidation = driver.ValidateActive();
        if (driverValidation.IsFailure)
            return driverValidation;

        var arrivalResult = ride.MarkDriverArrived(driver.Id, _timeProvider.GetUtcNow());
        if (arrivalResult.IsFailure)
            return arrivalResult;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}