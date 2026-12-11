using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.VehicleCategory.Queries.DTOs;

namespace Tawseelah.Application.Features.VehicleCategory.Queries.GetAllVehicleCategories;

public sealed record GetAllVehicleCategoriesQuery
    : IQuery<IReadOnlyList<VehicleCategoryResponse>>;
