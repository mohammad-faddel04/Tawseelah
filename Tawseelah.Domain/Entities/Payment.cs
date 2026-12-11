using Tawseelah.Domain.Enums;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.Entities;

public sealed class Payment : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid RideId { get; private set; }
    public Guid RiderId { get; private set; }
    public Money Amount { get; private set; } = null!;
    public PaymentStatus Status { get; private set; }
    public string IdempotencyKey { get; private set; } = null!;
    public string? ProviderReference { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? SettledAt { get; private set; }

    private Payment()
    {
    }

    private Payment(Guid rideId, Guid riderId, Money amount, string idempotencyKey, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        RideId = rideId;
        RiderId = riderId;
        Amount = amount;
        IdempotencyKey = idempotencyKey;
        Status = PaymentStatus.Pending;
        CreatedAt = createdAt;
    }

    public static Result<Payment> Create(
        Guid rideId,
        Guid riderId,
        Money amount,
        string idempotencyKey,
        DateTimeOffset createdAt)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (rideId == Guid.Empty)
            return Result.Failure<Payment>("Ride ID cannot be empty.");
        if (riderId == Guid.Empty)
            return Result.Failure<Payment>("Rider ID cannot be empty.");
        if (amount.Amount <= 0m)
            return Result.Failure<Payment>("Payment amount must be positive.");
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return Result.Failure<Payment>("An idempotency key is required.");

        var payment = new Payment(rideId, riderId, amount, idempotencyKey, createdAt);
        payment.AddDomainEvent(new PaymentCreatedDomainEvent(
            payment.Id, payment.RideId, payment.RiderId, payment.Amount, createdAt));
        return Result.Success(payment);
    }

    public Result Succeed(string providerReference, DateTimeOffset settledAt)
    {
        if (Status != PaymentStatus.Pending)
            return Result.Failure("Only a pending payment can succeed.");
        if (string.IsNullOrWhiteSpace(providerReference))
            return Result.Failure("Provider reference is required.");
        if (settledAt < CreatedAt)
            return Result.Failure("Settlement cannot predate payment creation.");

        ProviderReference = providerReference;
        SettledAt = settledAt;
        Status = PaymentStatus.Succeeded;
        AddDomainEvent(new PaymentSucceededDomainEvent(Id, providerReference, Amount, settledAt));
        return Result.Success();
    }

    public Result Fail(DateTimeOffset settledAt, string failureReason = "Payment failed.")
    {
        if (Status != PaymentStatus.Pending)
            return Result.Failure("Only a pending payment can fail.");
        if (settledAt < CreatedAt)
            return Result.Failure("Settlement cannot predate payment creation.");
        if (string.IsNullOrWhiteSpace(failureReason))
            return Result.Failure("A payment failure reason is required.");

        SettledAt = settledAt;
        Status = PaymentStatus.Failed;
        AddDomainEvent(new PaymentFailedDomainEvent(Id, Amount, failureReason, settledAt));
        return Result.Success();
    }
}
