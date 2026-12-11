using Tawseelah.Domain.Shared;

namespace Tawseelah.Domain.ValueObjects;

public sealed record Money
{
    public const string Currency = "JOD";

    public decimal Amount { get; }
    public string CurrencyCode => Currency;

    private Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money Zero => new(0m);

    public static Result<Money> Create(decimal amount)
    {
        if (amount < 0m)
            return Result.Failure<Money>("Money cannot be negative.");

        return Result.Success(new Money(decimal.Round(amount, 3, MidpointRounding.AwayFromZero)));
    }

    public Result<Money> Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Create(Amount + other.Amount);
    }

    public Result<Money> Subtract(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Create(Amount - other.Amount);
    }

    public Result<Money> Multiply(decimal multiplier)
    {
        if (multiplier < 0m)
            return Result.Failure<Money>("Multiplier cannot be negative.");

        return Create(Amount * multiplier);
    }

    public bool IsGreaterThan(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Amount > other.Amount;
    }
}
