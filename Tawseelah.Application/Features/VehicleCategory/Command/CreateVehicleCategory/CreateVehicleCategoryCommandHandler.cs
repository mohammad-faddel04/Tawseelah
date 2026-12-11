using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;
using VehicleCategoryEntity = Tawseelah.Domain.Entities.VehicleCategory;

namespace Tawseelah.Application.Features.VehicleCategory.Command.CreateVehicleCategory;

internal sealed class CreateVehicleCategoryCommandHandler
    : ICommandHandler<CreateVehicleCategoryCommand, Guid>
{
    private readonly IVehicleCategoryRepository _vehicleCategoryRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public CreateVehicleCategoryCommandHandler(
        IVehicleCategoryRepository vehicleCategoryRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _vehicleCategoryRepository = vehicleCategoryRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateVehicleCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var baseFareResult = Money.Create(request.BaseFare);
        if (baseFareResult.IsFailure)
            return Result.Failure<Guid>(baseFareResult.Error);

        var pricePerKmResult = Money.Create(request.PricePerKm);
        if (pricePerKmResult.IsFailure)
            return Result.Failure<Guid>(pricePerKmResult.Error);

        var pricePerMinuteResult = Money.Create(request.PricePerMinute);
        if (pricePerMinuteResult.IsFailure)
            return Result.Failure<Guid>(pricePerMinuteResult.Error);

        var categoryResult = VehicleCategoryEntity.Create(
            request.Name,
            baseFareResult.Value,
            pricePerKmResult.Value,
            pricePerMinuteResult.Value,
            _timeProvider.GetUtcNow());
        if (categoryResult.IsFailure)
            return Result.Failure<Guid>(categoryResult.Error);

        await _vehicleCategoryRepository.AddAsync(categoryResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(categoryResult.Value.Id);
    }
}
