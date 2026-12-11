using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.VehicleCategory.Queries.DTOs;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Features.VehicleCategory.Queries.GetAllVehicleCategories;

internal sealed class GetAllVehicleCategoriesQueryHandler
    : IQueryHandler<GetAllVehicleCategoriesQuery, IReadOnlyList<VehicleCategoryResponse>>
{
    private readonly IVehicleCategoryRepository _vehicleCategoryRepository;

    public GetAllVehicleCategoriesQueryHandler(IVehicleCategoryRepository vehicleCategoryRepository)
    {
        _vehicleCategoryRepository = vehicleCategoryRepository;
    }

    public async Task<Result<IReadOnlyList<VehicleCategoryResponse>>> Handle(
        GetAllVehicleCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var categories = await _vehicleCategoryRepository.GetAllAsync(cancellationToken);
        IReadOnlyList<VehicleCategoryResponse> response = categories
            .Select(category => new VehicleCategoryResponse(
                category.Id,
                category.Name,
                category.BaseFare.Amount,
                category.PricePerKm.Amount,
                category.PricePerMinute.Amount,
                Money.Currency,
                category.IsActive))
            .ToArray();

        return Result.Success(response);
    }
}
