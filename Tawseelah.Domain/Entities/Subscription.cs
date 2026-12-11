using Tawseelah.Domain.Shared;
using Tawseelah.Domain.Events;

namespace Tawseelah.Domain.Entities;

public sealed class Subscription : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid RiderId { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public DateTimeOffset ExpiryDate { get; private set; }

    private Subscription()
    {
    }

    private Subscription(
        Guid riderId,
        decimal discountPercentage,
        DateTimeOffset expiryDate,
        DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        RiderId = riderId;
        DiscountPercentage = discountPercentage;
        ExpiryDate = expiryDate;
    }

    public static Result<Subscription> Create(
        Guid riderId,
        decimal discountPercentage,
        DateTimeOffset expiryDate,
        DateTimeOffset createdAt)
    {
        if (riderId == Guid.Empty)
            return Result.Failure<Subscription>("Rider ID cannot be empty.");

        if (discountPercentage <= 0 || discountPercentage > 100)
            return Result.Failure<Subscription>("Discount must be between 1 and 100 percent.");

        if (expiryDate <= createdAt)
            return Result.Failure<Subscription>("Expiry date must be in the future.");

        var subscription = new Subscription(riderId, discountPercentage, expiryDate, createdAt);
        subscription.AddDomainEvent(new SubscriptionCreatedDomainEvent(
            subscription.Id, subscription.RiderId, subscription.DiscountPercentage,
            subscription.ExpiryDate, createdAt));
        return Result.Success(subscription);
    }

    public bool IsValid(DateTimeOffset asOf) => asOf < ExpiryDate;

    public Result Renew(int daysToAdd, DateTimeOffset renewedAt)
    {
        if (daysToAdd <= 0)
            return Result.Failure("Must add a positive number of days.");

        if (renewedAt >= ExpiryDate)
        {
            ExpiryDate = renewedAt.AddDays(daysToAdd);
        }
        else
        {
            ExpiryDate = ExpiryDate.AddDays(daysToAdd);
        }

        AddDomainEvent(new SubscriptionRenewedDomainEvent(Id, daysToAdd, ExpiryDate, renewedAt));
        return Result.Success();
    }
}