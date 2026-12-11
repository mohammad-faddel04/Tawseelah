namespace Tawseelah.Application.Features.Rider.Queries.DTOs;

public sealed record VehicleCategoryOptionResponse(
    Guid VehicleCategoryId,
    string Name,
    decimal BaseFare,
    decimal PricePerKm,
    decimal PricePerMinute,
    string Currency);
