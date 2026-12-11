namespace Tawseelah.Application.Features.VehicleCategory.Queries.DTOs;

public sealed record VehicleCategoryResponse(
    Guid VehicleCategoryId,
    string Name,
    decimal BaseFare,
    decimal PricePerKm,
    decimal PricePerMinute,
    string Currency,
    bool IsActive);
