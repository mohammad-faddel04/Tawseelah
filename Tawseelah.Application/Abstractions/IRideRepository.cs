using Tawseelah.Domain.Entities;

namespace Tawseelah.Application.Abstractions;

public interface IRideRepository
{
    // --- Methods for finding the specific Ride we want to change ---
    Task<Ride?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Ride?> GetByIdWithRatingsAsync(Guid id, CancellationToken cancellationToken = default);
    
    // We need these for guard checks (e.g., "Cannot request if already riding")
    Task<Ride?> GetActiveRideByRiderIdAsync(Guid riderId, CancellationToken cancellationToken = default);
    Task<Ride?> GetActiveRideByDriverIdAsync(Guid driverId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ride>> GetRequestedAsync(CancellationToken cancellationToken = default);
    
    // --- Method for adding a brand new Ride ---
    Task AddAsync(Ride ride, CancellationToken cancellationToken = default);

    // For a specific rider looking at their past receipts (ADD THIS)
    Task<IReadOnlyList<Ride>> GetRideHistoryByRiderIdAsync(Guid riderId, CancellationToken cancellationToken = default);

}   