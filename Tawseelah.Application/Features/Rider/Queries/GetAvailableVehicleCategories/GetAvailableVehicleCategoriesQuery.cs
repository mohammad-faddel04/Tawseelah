using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Queries.DTOs;

namespace Tawseelah.Application.Features.Rider.Queries.GetAvailableVehicleCategories;

public sealed record GetAvailableVehicleCategoriesQuery
    : IQuery<IReadOnlyList<VehicleCategoryOptionResponse>>;
