using Tawseelah.Domain.Entities;

namespace Tawseelah.Application.Abstractions;

public interface IPaymentRepository
{
    Task<Payment?> GetByRideIdAsync(Guid rideId, CancellationToken cancellationToken = default);
    Task<Payment?> GetByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payment>> GetHistoryByRiderIdAsync(Guid riderId, CancellationToken cancellationToken = default);
    Task AddAsync(Payment payment, CancellationToken cancellationToken = default);
}
