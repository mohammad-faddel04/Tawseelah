using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rides.Commands.AcceptRide;

internal sealed class AcceptRideCommandHandler : ICommandHandler<AcceptRideCommand>
{
    private readonly IRideRepository _rideRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDriverRepository _driverRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly TimeProvider _timeProvider;

    public AcceptRideCommandHandler(
        IRideRepository rideRepository,
        IUnitOfWork unitOfWork,
        IDriverRepository driverRepository,
        IVehicleRepository vehicleRepository,
        ICurrentUserService currentUserService,
        TimeProvider timeProvider)
    {
        _rideRepository = rideRepository;
        _unitOfWork = unitOfWork;
        _driverRepository = driverRepository;
        _vehicleRepository = vehicleRepository;
        _currentUserService = currentUserService;
        _timeProvider = timeProvider;
    }

    public async Task<Result> Handle(AcceptRideCommand request, CancellationToken cancellationToken)
    {
        var driverId = _currentUserService.UserId;
        if (driverId is null)
        {
            return Result.Failure(
                "An authenticated driver is required.",
                ResultErrorType.Unauthorized);
        }

        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);
        if (ride == null)
        {
            return Result.Failure("Ride not found.", ResultErrorType.NotFound);
        }

        var driver = await _driverRepository.GetByIdAsync(driverId.Value, cancellationToken);
        if (driver is null)
            return Result.Failure("Driver not found.", ResultErrorType.NotFound);

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Result.Failure("Vehicle not found.", ResultErrorType.NotFound);

        var driverValidation = driver.ValidateCanAcceptRide(vehicle.Id);
        if (driverValidation.IsFailure)
            return driverValidation;

        var timestamp = _timeProvider.GetUtcNow();
        var acceptanceResult = ride.AcceptDriver(
            driver.Id,
            vehicle.Id,
            vehicle.VehicleCategoryId,
            timestamp);
        if (acceptanceResult.IsFailure)
            return acceptanceResult;

        var driverResult = driver.SetBusy(timestamp);
        if (driverResult.IsFailure)
            return driverResult;

        driverResult = driver.RecordRideAccepted(timestamp);
        if (driverResult.IsFailure)
            return driverResult;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
