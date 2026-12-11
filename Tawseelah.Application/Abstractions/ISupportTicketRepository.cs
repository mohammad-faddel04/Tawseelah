using Tawseelah.Domain.Entities;

namespace Tawseelah.Application.Abstractions;

public interface ISupportTicketRepository
{
    Task<SupportTicket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SupportTicket>> GetByRideIdAsync(Guid rideId, CancellationToken cancellationToken = default);
    Task AddAsync(SupportTicket supportTicket, CancellationToken cancellationToken = default);
}
