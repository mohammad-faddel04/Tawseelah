using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Features.VehicleCategory.Command.UpdateVehicleCategoryPricing;

internal sealed class UpdateVehicleCategoryPricingCommandHandler
    : ICommandHandler<UpdateVehicleCategoryPricingCommand>
{
    private readonly IVehicleCategoryRepository _vehicleCategoryRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateVehicleCategoryPricingCommandHandler(
        IVehicleCategoryRepository vehicleCategoryRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _vehicleCategoryRepository = vehicleCategoryRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateVehicleCategoryPricingCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _vehicleCategoryRepository.GetByIdAsync(
            request.VehicleCategoryId,
            cancellationToken);
        if (category is null)
            return Result.Failure("Vehicle category not found.", ResultErrorType.NotFound);

        var baseFareResult = Money.Create(request.BaseFare);
        if (baseFareResult.IsFailure)
            return Result.Failure(baseFareResult.Error);

        var pricePerKmResult = Money.Create(request.PricePerKm);
        if (pricePerKmResult.IsFailure)
            return Result.Failure(pricePerKmResult.Error);

        var pricePerMinuteResult = Money.Create(request.PricePerMinute);
        if (pricePerMinuteResult.IsFailure)
            return Result.Failure(pricePerMinuteResult.Error);

        var updateResult = category.UpdatePricing(
            baseFareResult.Value,
            pricePerKmResult.Value,
            pricePerMinuteResult.Value,
            _timeProvider.GetUtcNow());
        if (updateResult.IsFailure)
            return updateResult;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
