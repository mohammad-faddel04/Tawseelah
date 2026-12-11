using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Persistence.Repositories;

internal sealed class VehicleRepository : IVehicleRepository
{
    private readonly ApplicationDbContext _dbContext;

    public VehicleRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Vehicles
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Vehicle>> GetByCategoryIdAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Vehicles
            .AsNoTracking()
            .Where(vehicle => vehicle.VehicleCategoryId == categoryId)
            .OrderBy(vehicle => vehicle.Make)
            .ThenBy(vehicle => vehicle.Model)
            .ToListAsync(cancellationToken);
    }

    public async Task<Vehicle?> GetForDriverAsync(Guid driverId, CancellationToken cancellationToken = default)
    {
        //only Driver holds VehicleId, join through Drivers to return the vehicleId
        return await _dbContext.Drivers
            .Where(d => d.Id == driverId)
            .Join(
                _dbContext.Vehicles,
                d => d.VehicleId,
                v => v.Id,
                (_, v) => v)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        await _dbContext.Vehicles.AddAsync(vehicle, cancellationToken);
    }
}