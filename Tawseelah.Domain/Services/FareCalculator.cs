using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Services;

public sealed class FareCalculator : IFareCalculator
{
    public Result<Money> CalculateFare(
        Money baseFare,
        Money pricePerKm,
        Money pricePerMinute,
        double distanceKm,
        double durationMinutes,
        decimal discountPercentage = 0m,
        decimal surgeMultiplier = 1m)
    {
        ArgumentNullException.ThrowIfNull(baseFare);
        ArgumentNullException.ThrowIfNull(pricePerKm);
        ArgumentNullException.ThrowIfNull(pricePerMinute);

        if (discountPercentage < 0m || discountPercentage > 100m)
            return Result.Failure<Money>("Discount percentage must be between 0 and 100.");

        if (!double.IsFinite(distanceKm) || distanceKm < 0d)
            return Result.Failure<Money>("Distance must be a finite non-negative value.");

        if (!double.IsFinite(durationMinutes) || durationMinutes < 0d)
            return Result.Failure<Money>("Duration must be a finite non-negative value.");

        if (surgeMultiplier <= 0m)
            return Result.Failure<Money>("Surge multiplier must be greater than zero.");

        var subtotal = baseFare.Amount
            + (decimal)distanceKm * pricePerKm.Amount
            + (decimal)durationMinutes * pricePerMinute.Amount;
        var finalAmount = subtotal * surgeMultiplier * (1m - discountPercentage / 100m);

        return Money.Create(finalAmount);
    }
}
