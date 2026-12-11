using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Persistence.Repositories;

internal sealed class SupportTicketRepository : ISupportTicketRepository
{
    private readonly ApplicationDbContext _dbContext;

    public SupportTicketRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SupportTicket?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SupportTickets
            .FirstOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportTicket>> GetByRideIdAsync(
        Guid rideId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SupportTickets
            .AsNoTracking()
            .Where(ticket => ticket.RideId == rideId)
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        SupportTicket supportTicket,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SupportTickets.AddAsync(supportTicket, cancellationToken);
    }
}
