using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Entities;

public sealed class WalletTransaction : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid RiderId { get; private set; }
    public WalletTransactionType Type { get; private set; }
    public Money Amount { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }

    private WalletTransaction()
    {
    }

    private WalletTransaction(Guid riderId, WalletTransactionType type, Money amount, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        RiderId = riderId;
        Type = type;
        Amount = amount;
        CreatedAt = createdAt;
    }

    public static Result<WalletTransaction> Create(
        Guid riderId,
        WalletTransactionType type,
        Money amount,
        DateTimeOffset createdAt)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (riderId == Guid.Empty)
            return Result.Failure<WalletTransaction>("Rider ID cannot be empty.");
        if (amount.Amount <= 0m)
            return Result.Failure<WalletTransaction>("Transaction amount must be greater than zero.");
        if (!Enum.IsDefined(type))
            return Result.Failure<WalletTransaction>("Transaction type is invalid.");

        var transaction = new WalletTransaction(riderId, type, amount, createdAt);
        transaction.AddDomainEvent(new WalletTransactionCreatedDomainEvent(
            transaction.Id, transaction.RiderId, transaction.Type, transaction.Amount, createdAt));
        return Result.Success(transaction);
    }
}
