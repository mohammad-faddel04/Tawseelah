using Tawseelah.Domain.Entities;

namespace Tawseelah.Application.Abstractions;

public interface ISubscriptionRepository
{
    Task<Subscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Subscription?> GetActiveByRiderIdAsync(
        Guid riderId,
        DateTimeOffset asOf,
        CancellationToken cancellationToken = default);
    Task AddAsync(Subscription subscription, CancellationToken cancellationToken = default);
}
