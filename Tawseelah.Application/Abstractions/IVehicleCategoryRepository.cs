using System;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Application.Abstractions;

public interface IVehicleCategoryRepository
{
    Task<VehicleCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VehicleCategory>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(VehicleCategory vehicleCategory, CancellationToken cancellationToken = default);
}