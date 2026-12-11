using Microsoft.EntityFrameworkCore;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Queries.DTOs;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Infrastructure.Persistence.Repositories;

internal sealed class RiderReadPort : IRiderReadPort
{
    private readonly ApplicationDbContext _dbContext;

    public RiderReadPort(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<VehicleCategoryOptionResponse>> GetAvailableVehicleCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.VehicleCategories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .Select(category => new VehicleCategoryOptionResponse(
                category.Id,
                category.Name,
                category.BaseFare.Amount,
                category.PricePerKm.Amount,
                category.PricePerMinute.Amount,
                Money.Currency))
            .ToListAsync(cancellationToken);
    }

    public async Task<RiderWalletOverviewResponse?> GetWalletOverviewAsync(
        Guid riderId,
        CancellationToken cancellationToken = default)
    {
        var rider = await _dbContext.Riders
            .AsNoTracking()
            .Where(item => item.Id == riderId)
            .Select(item => new
            {
                item.Id,
                Balance = item.WalletBalance.Amount
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (rider is null)
            return null;

        var paymentMethods = await _dbContext.Set<PaymentMethod>()
            .AsNoTracking()
            .Where(paymentMethod => EF.Property<Guid>(paymentMethod, "RiderId") == riderId)
            .OrderByDescending(paymentMethod => paymentMethod.IsDefault)
            .ThenBy(paymentMethod => paymentMethod.Id)
            .Select(paymentMethod => new RiderPaymentMethodResponse(
                paymentMethod.Id,
                paymentMethod.Last4Digits,
                paymentMethod.IsDefault))
            .ToListAsync(cancellationToken);

        var transactions = await _dbContext.Set<WalletTransaction>()
            .AsNoTracking()
            .Where(transaction => transaction.RiderId == riderId)
            .OrderByDescending(transaction => transaction.CreatedAt)
            .Take(10)
            .Select(transaction => new
            {
                transaction.Id,
                transaction.Type,
                Amount = transaction.Amount.Amount,
                transaction.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new RiderWalletOverviewResponse(
            rider.Id,
            rider.Balance,
            Money.Currency,
            paymentMethods,
            transactions
                .Select(transaction => new WalletTransactionResponse(
                    transaction.Id,
                    transaction.Type.ToString(),
                    transaction.Amount,
                    Money.Currency,
                    transaction.CreatedAt))
                .ToArray());
    }
}
