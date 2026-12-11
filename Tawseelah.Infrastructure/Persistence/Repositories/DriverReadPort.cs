using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Enums;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Infrastructure.Persistence.Repositories;

internal sealed class DriverReadPort : IDriverReadPort
{
    private static readonly RideStatus[] ActiveRideStatuses =
    [
        RideStatus.Accepted,
        RideStatus.DriverArrived,
        RideStatus.InProgress
    ];

    private readonly ApplicationDbContext _dbContext;
    private readonly TimeProvider _timeProvider;

    public DriverReadPort(ApplicationDbContext dbContext, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<Guid>> GetEligibleDriverIdsAsync(
        IReadOnlyCollection<Guid> candidateDriverIds,
        Guid vehicleCategoryId,
        CancellationToken cancellationToken = default)
    {
        var candidateIds = candidateDriverIds.ToArray();
        if (candidateIds.Length == 0)
            return Array.Empty<Guid>();

        return await (
            from driver in _dbContext.Drivers.AsNoTracking()
            join vehicle in _dbContext.Vehicles.AsNoTracking()
                on driver.VehicleId equals vehicle.Id
            join category in _dbContext.VehicleCategories.AsNoTracking()
                on vehicle.VehicleCategoryId equals category.Id
            where candidateIds.Contains(driver.Id)
                && driver.IsActive
                && driver.Status == DriverStatus.Online
                && category.IsActive
                && category.Id == vehicleCategoryId
            select driver.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<DriverDashboardResponse?> GetDashboardAsync(
        Guid driverId,
        CancellationToken cancellationToken = default)
    {
        var query =
            from driver in _dbContext.Drivers.AsNoTracking()
            join vehicle in _dbContext.Vehicles.AsNoTracking()
                on driver.VehicleId equals vehicle.Id
            join category in _dbContext.VehicleCategories.AsNoTracking()
                on vehicle.VehicleCategoryId equals category.Id
            where driver.Id == driverId
            select new DriverDashboardResponse(
                driver.Id,
                driver.FirstName,
                driver.LastName,
                driver.PhoneNumber,
                driver.IsActive,
                driver.Status,
                driver.TotalRatedTrips == 0
                    ? 5d
                    : (double)driver.TotalRatingScore / driver.TotalRatedTrips,
                driver.EarningsBalance.Amount,
                Money.Currency,
                driver.LicenseExpiryDate,
                driver.InsuranceExpiryDate,
                driver.CurrentLocation == null
                    ? null
                    : new DriverLocationResponse(
                        driver.CurrentLocation.Latitude,
                        driver.CurrentLocation.Longitude,
                        driver.LocationUpdatedAt),
                new DriverVehicleResponse(
                    vehicle.Id,
                    vehicle.Make,
                    vehicle.Model,
                    vehicle.LicensePlate,
                    vehicle.Color,
                    category.Name));

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PendingRideOfferResponse>> GetPendingRideOffersAsync(
        Guid driverId,
        CancellationToken cancellationToken = default)
    {
        var vehicleCategoryId = await (
            from driver in _dbContext.Drivers.AsNoTracking()
            join vehicle in _dbContext.Vehicles.AsNoTracking()
                on driver.VehicleId equals vehicle.Id
            join category in _dbContext.VehicleCategories.AsNoTracking()
                on vehicle.VehicleCategoryId equals category.Id
            where driver.Id == driverId
                && driver.IsActive
                && driver.Status == DriverStatus.Online
                && category.IsActive
            select category.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (vehicleCategoryId == Guid.Empty)
            return Array.Empty<PendingRideOfferResponse>();

        var cutoff = _timeProvider.GetUtcNow() - RideOfferSettings.OfferLifetime;
        var offerLifetimeMinutes = RideOfferSettings.OfferLifetime.TotalMinutes;

        return await _dbContext.Rides
            .AsNoTracking()
            .Where(ride =>
                ride.RequestedCategoryId == vehicleCategoryId
                && ride.Status == RideStatus.Requested
                && ride.CreatedAt > cutoff)
            .OrderBy(ride => ride.CreatedAt)
            .Select(ride => new PendingRideOfferResponse(
                ride.Id,
                ride.PickupLocation,
                ride.DropoffLocation,
                ride.PickupCoordinates.Latitude,
                ride.PickupCoordinates.Longitude,
                ride.DropoffCoordinates.Latitude,
                ride.DropoffCoordinates.Longitude,
                ride.Fare.Amount,
                Money.Currency,
                ride.Status,
                ride.CreatedAt,
                ride.CreatedAt.AddMinutes(offerLifetimeMinutes)))
            .ToListAsync(cancellationToken);
    }

    public async Task<DriverActiveRideResponse?> GetActiveRideAsync(
        Guid driverId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Rides
            .AsNoTracking()
            .Where(ride =>
                ride.DriverId == driverId
                && ActiveRideStatuses.Contains(ride.Status))
            .OrderByDescending(ride => ride.CreatedAt)
            .Select(ride => new DriverActiveRideResponse(
                ride.Id,
                ride.Status,
                ride.RiderId,
                ride.PickupLocation,
                ride.DropoffLocation,
                ride.PickupCoordinates.Latitude,
                ride.PickupCoordinates.Longitude,
                ride.DropoffCoordinates.Latitude,
                ride.DropoffCoordinates.Longitude,
                ride.Fare.Amount,
                Money.Currency,
                ride.CreatedAt,
                ride.DriverArrivedAt,
                ride.StartedAt))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
