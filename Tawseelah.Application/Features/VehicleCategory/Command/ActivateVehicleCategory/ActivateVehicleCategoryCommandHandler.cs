using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.VehicleCategory.Command.ActivateVehicleCategory;

internal sealed class ActivateVehicleCategoryCommandHandler
    : ICommandHandler<ActivateVehicleCategoryCommand>
{
    private readonly IVehicleCategoryRepository _vehicleCategoryRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public ActivateVehicleCategoryCommandHandler(
        IVehicleCategoryRepository vehicleCategoryRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _vehicleCategoryRepository = vehicleCategoryRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        ActivateVehicleCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _vehicleCategoryRepository.GetByIdAsync(
            request.VehicleCategoryId,
            cancellationToken);
        if (category is null)
            return Result.Failure("Vehicle category not found.", ResultErrorType.NotFound);

        var result = category.Activate(_timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
