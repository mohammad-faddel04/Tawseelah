using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using VehicleEntity = Tawseelah.Domain.Entities.Vehicle;

namespace Tawseelah.Application.Features.Vehicle.Command.CreateVehicle;

internal sealed class CreateVehicleCommandHandler : ICommandHandler<CreateVehicleCommand, Guid>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IVehicleCategoryRepository _vehicleCategoryRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public CreateVehicleCommandHandler(
        IVehicleRepository vehicleRepository,
        IVehicleCategoryRepository vehicleCategoryRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _vehicleRepository = vehicleRepository;
        _vehicleCategoryRepository = vehicleCategoryRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateVehicleCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _vehicleCategoryRepository.GetByIdAsync(
            request.VehicleCategoryId,
            cancellationToken);
        if (category is null)
            return Result.Failure<Guid>("Vehicle category not found.", ResultErrorType.NotFound);

        var vehicleResult = VehicleEntity.Create(
            request.VehicleCategoryId,
            request.Make,
            request.Model,
            request.LicensePlate,
            request.Color,
            _timeProvider.GetUtcNow());
        if (vehicleResult.IsFailure)
            return Result.Failure<Guid>(vehicleResult.Error);

        await _vehicleRepository.AddAsync(vehicleResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(vehicleResult.Value.Id);
    }
}
