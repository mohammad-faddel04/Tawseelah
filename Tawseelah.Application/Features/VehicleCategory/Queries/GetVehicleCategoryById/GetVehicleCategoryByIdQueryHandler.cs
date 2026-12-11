using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.VehicleCategory.Queries.DTOs;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Features.VehicleCategory.Queries.GetVehicleCategoryById;

internal sealed class GetVehicleCategoryByIdQueryHandler
    : IQueryHandler<GetVehicleCategoryByIdQuery, VehicleCategoryResponse>
{
    private readonly IVehicleCategoryRepository _vehicleCategoryRepository;

    public GetVehicleCategoryByIdQueryHandler(IVehicleCategoryRepository vehicleCategoryRepository)
    {
        _vehicleCategoryRepository = vehicleCategoryRepository;
    }

    public async Task<Result<VehicleCategoryResponse>> Handle(
        GetVehicleCategoryByIdQuery request,
        CancellationToken cancellationToken)
    {
        var category = await _vehicleCategoryRepository.GetByIdAsync(
            request.VehicleCategoryId,
            cancellationToken);

        if (category is null)
            return Result.Failure<VehicleCategoryResponse>(
                "Vehicle category not found.",
                ResultErrorType.NotFound);

        return Result.Success(new VehicleCategoryResponse(
            category.Id,
            category.Name,
            category.BaseFare.Amount,
            category.PricePerKm.Amount,
            category.PricePerMinute.Amount,
            Money.Currency,
            category.IsActive));
    }
}
