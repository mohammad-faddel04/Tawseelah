using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Persistence.Repositories;

internal sealed class VehicleCategoryRepository : IVehicleCategoryRepository
{
    private readonly ApplicationDbContext _dbContext;

    public VehicleCategoryRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<VehicleCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.VehicleCategories
            .FirstOrDefaultAsync(vc => vc.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<VehicleCategory>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.VehicleCategories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(VehicleCategory vehicleCategory, CancellationToken cancellationToken = default)
    {
        await _dbContext.VehicleCategories.AddAsync(vehicleCategory, cancellationToken);
    }
}