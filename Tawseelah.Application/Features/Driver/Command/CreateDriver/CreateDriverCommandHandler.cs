using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using DriverEntity = Tawseelah.Domain.Entities.Driver;

namespace Tawseelah.Application.Features.Driver.Command.CreateDriver;

internal sealed class CreateDriverCommandHandler : ICommandHandler<CreateDriverCommand>
{
    private readonly IDriverRepository _driverRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public CreateDriverCommandHandler(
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
        CreateDriverCommand request,
        CancellationToken cancellationToken)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Result.Failure("Vehicle not found.", ResultErrorType.NotFound);

        var result = DriverEntity.Create(
            request.AuthId,
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.VehicleId,
            _timeProvider.GetUtcNow());
        if (result.IsFailure)
            return Result.Failure(result.Error);

        await _driverRepository.AddAsync(result.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
