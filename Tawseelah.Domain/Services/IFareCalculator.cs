using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Services;

public interface IFareCalculator
{
    Result<Money> CalculateFare(
        Money baseFare,
        Money pricePerKm,
        Money pricePerMinute,
        double distanceKm,
        double durationMinutes,
        decimal discountPercentage = 0m,
        decimal surgeMultiplier = 1m);
}
