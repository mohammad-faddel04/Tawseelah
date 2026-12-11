using Tawseelah.Domain.Shared;
using Tawseelah.Domain.Events;

namespace Tawseelah.Domain.Entities;

public sealed class PaymentMethod : AggregateRoot
{
    public string Token { get; private set; } = null!;
    public string Last4Digits { get; private set; } = null!;

    private PaymentMethod()
    {
    }

    private PaymentMethod(string token, string last4Digits)
    {
        Id = Guid.NewGuid();
        Token = token;
        Last4Digits = last4Digits;
        IsDefault = false;
    }

    public Guid Id { get; private set; }
    public bool IsDefault { get; private set; }

    public static Result<PaymentMethod> Create(
        string token,
        string last4Digits,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Result.Failure<PaymentMethod>("Token cannot be empty.");

        if (last4Digits is null || last4Digits.Length != 4 ||
            last4Digits.Any(character => character is < '0' or > '9'))
        {
            return Result.Failure<PaymentMethod>("Last four digits must contain exactly four digits.");
        }

        var paymentMethod = new PaymentMethod(token, last4Digits);
        paymentMethod.AddDomainEvent(new PaymentMethodCreatedDomainEvent(paymentMethod.Id, createdAt));
        return Result.Success(paymentMethod);
    }

    internal void SetAsDefault(bool isDefault, DateTimeOffset timestamp)
    {
        if (IsDefault == isDefault)
            return;

        IsDefault = isDefault;
        AddDomainEvent(new PaymentMethodDefaultChangedDomainEvent(Id, isDefault, timestamp));
    }
}