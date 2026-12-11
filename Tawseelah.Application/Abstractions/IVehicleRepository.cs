using Tawseelah.Domain.Entities;

namespace Tawseelah.Application.Abstractions;

public interface IVehicleRepository
{
    Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Vehicle>> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default);
    Task<Vehicle?> GetForDriverAsync(Guid driverId, CancellationToken cancellationToken = default);
    Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default);
}
