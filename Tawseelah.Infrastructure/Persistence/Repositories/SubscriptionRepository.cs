using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Persistence.Repositories;

internal sealed class SubscriptionRepository : ISubscriptionRepository
{
    private readonly ApplicationDbContext _dbContext;

    public SubscriptionRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Subscription?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Subscriptions
            .FirstOrDefaultAsync(subscription => subscription.Id == id, cancellationToken);
    }

    public async Task<Subscription?> GetActiveByRiderIdAsync(
        Guid riderId,
        DateTimeOffset asOf,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Subscriptions
            .AsNoTracking()
            .Where(subscription =>
                subscription.RiderId == riderId
                && subscription.ExpiryDate > asOf)
            .OrderByDescending(subscription => subscription.ExpiryDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(
        Subscription subscription,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Subscriptions.AddAsync(subscription, cancellationToken);
    }
}
