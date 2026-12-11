using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.VehicleCategory.Command.DeactivateVehicleCategory;

internal sealed class DeactivateVehicleCategoryCommandHandler
    : ICommandHandler<DeactivateVehicleCategoryCommand>
{
    private readonly IVehicleCategoryRepository _vehicleCategoryRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateVehicleCategoryCommandHandler(
        IVehicleCategoryRepository vehicleCategoryRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _vehicleCategoryRepository = vehicleCategoryRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeactivateVehicleCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _vehicleCategoryRepository.GetByIdAsync(
            request.VehicleCategoryId,
            cancellationToken);
        if (category is null)
            return Result.Failure("Vehicle category not found.", ResultErrorType.NotFound);

        var result = category.Deactivate(_timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
