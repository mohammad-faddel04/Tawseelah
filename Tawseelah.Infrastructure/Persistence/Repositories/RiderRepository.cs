using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Persistence.Repositories;

internal sealed class RiderRepository : IRiderRepository
{
    private readonly ApplicationDbContext _dbContext;

    public RiderRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Rider?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Riders
            .Include(rider => rider.PaymentMethods)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<Rider?> GetByIdWithPaymentMethodsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Riders
            .AsNoTracking()
            .Include(rider => rider.PaymentMethods)
            .FirstOrDefaultAsync(rider => rider.Id == id, cancellationToken);
    }

    public async Task AddAsync(Rider rider, CancellationToken cancellationToken = default)
    {
        await _dbContext.Riders.AddAsync(rider, cancellationToken);
    }
}