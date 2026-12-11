using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;

namespace Tawseelah.Infrastructure.Persistence.Repositories;

internal sealed class DriverRepository : IDriverRepository
{
    private readonly ApplicationDbContext _dbContext;

    public DriverRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Drivers
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Driver>> GetOnlineAsync(CancellationToken cancellationToken = default)
    {
        // Adjust to d.IsOnline if your Driver uses a bool instead of DriverStatus enum
        return await _dbContext.Drivers
            .AsNoTracking()
            .Where(d => d.Status == DriverStatus.Online)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Driver driver, CancellationToken cancellationToken = default)
    {
        await _dbContext.Drivers.AddAsync(driver, cancellationToken);
    }

    // Remove this method (and from IDriverRepository) once no handler calls it
    public Task SaveAsync(Driver driver, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(driver).State == EntityState.Detached)
        {
            _dbContext.Drivers.Update(driver);
        }

        return Task.CompletedTask;
    }
}