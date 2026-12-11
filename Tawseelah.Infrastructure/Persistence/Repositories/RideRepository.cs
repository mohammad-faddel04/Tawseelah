using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;
namespace Tawseelah.Infrastructure.Persistence;
internal sealed class RideRepository :IRideRepository
{
    private static readonly RideStatus[] ActiveStatuses=
    [
        RideStatus.Accepted,
        RideStatus.Requested,
        RideStatus.DriverArrived,
        RideStatus.InProgress
    ];
    private readonly ApplicationDbContext _dbContext;
    public RideRepository(ApplicationDbContext dbContext)
    {
        _dbContext=dbContext;
    }
    public async Task<Ride?> GetByIdAsync(Guid id,CancellationToken cancellationToken=default)
    {
        return await _dbContext.Rides
        .FirstOrDefaultAsync(r=>r.Id==id,cancellationToken);
    }
    public async Task<Ride?> GetByIdWithRatingsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Rides
            .Include(ride => ride.Ratings)
            .FirstOrDefaultAsync(ride => ride.Id == id, cancellationToken);
    }
    public async Task<Ride?> GetActiveRideByRiderIdAsync(Guid riderId,CancellationToken cancellationToken)
    {
        return await _dbContext.Rides
        .FirstOrDefaultAsync(
            r=>r.RiderId==riderId&&ActiveStatuses.Contains(r.Status),
            cancellationToken);
    }
    public async Task<Ride?> GetActiveRideByDriverIdAsync(Guid driverId,CancellationToken cancellationToken)
    {
        return await _dbContext.Rides
        .FirstOrDefaultAsync(r=>r.DriverId==driverId&&ActiveStatuses.Contains(r.Status)
        ,cancellationToken);
    }
    public async Task<IReadOnlyList<Ride>> GetRequestedAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Rides
        .AsNoTracking()
        .Where(r=>r.Status==RideStatus.Requested)
        .OrderBy(r=>r.CreatedAt)
        .ToListAsync(cancellationToken);
    }
    public async Task AddAsync(Ride ride,CancellationToken cancellationToken=default)
    {
        await _dbContext.Rides
        .AddAsync(ride,cancellationToken);
    }
    public async Task<IReadOnlyList<Ride>> GetRideHistoryByRiderIdAsync(
        Guid riderId,
        CancellationToken cancellationToken = default)
    {
        // Read-only list: AsNoTracking() skips EF Core change-tracker snapshots for better performance
        return await _dbContext.Rides
            .AsNoTracking()
            .Where(r => r.RiderId == riderId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}