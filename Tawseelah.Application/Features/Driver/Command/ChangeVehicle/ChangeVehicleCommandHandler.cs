using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Driver.Command.ChangeVehicle;

internal sealed class ChangeVehicleCommandHandler : ICommandHandler<ChangeVehicleCommand>
{
    private readonly IDriverRepository _driverRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeVehicleCommandHandler(
        IDriverRepository driverRepository,
        IVehicleRepository vehicleRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _driverRepository = driverRepository;
        _vehicleRepository = vehicleRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        ChangeVehicleCommand request,
        CancellationToken cancellationToken)
    {
        var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
        if (driver is null)
            return Result.Failure("Driver not found.", ResultErrorType.NotFound);

        var vehicle = await _vehicleRepository.GetByIdAsync(request.NewVehicleId, cancellationToken);
        if (vehicle is null)
            return Result.Failure("Vehicle not found.", ResultErrorType.NotFound);

        var result = driver.ChangeVehicle(request.NewVehicleId, _timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
