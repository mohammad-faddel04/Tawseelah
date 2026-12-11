using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Events;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Domain.UnitTests;

public sealed class PaymentAndValueObjectTests
{
    [Fact]
    public void Payment_creation_and_success_are_one_way_transitions()
    {
        var payment = Payment.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Money.Create(12.3456m).Value,
            "payment-key",
            DomainTestData.Start).Value;

        Assert.Equal(12.346m, payment.Amount.Amount);
        Assert.IsType<PaymentCreatedDomainEvent>(Assert.Single(payment.DomainEvents));
        Assert.True(payment.Succeed("provider-ref", DomainTestData.Start.AddMinutes(1)).IsSuccess);
        Assert.Equal("provider-ref", payment.ProviderReference);
        Assert.IsType<PaymentSucceededDomainEvent>(payment.DomainEvents.Last());
        Assert.True(payment.Succeed("duplicate", DomainTestData.Start.AddMinutes(2)).IsFailure);
        Assert.True(payment.Fail(DomainTestData.Start.AddMinutes(2), "late failure").IsFailure);
        Assert.Equal(2, payment.DomainEvents.Count);
    }

    [Fact]
    public void Failed_payment_preserves_gateway_reason_and_cannot_be_captured_again()
    {
        var payment = Payment.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Money.Create(3m).Value,
            "payment-key",
            DomainTestData.Start).Value;
        const string reason = "issuer declined transaction";

        Assert.True(payment.Fail(DomainTestData.Start.AddMinutes(1), reason).IsSuccess);
        var failedEvent = Assert.IsType<PaymentFailedDomainEvent>(payment.DomainEvents.Last());
        Assert.Equal(reason, failedEvent.FailureReason);
        Assert.True(payment.Succeed("provider-ref", DomainTestData.Start.AddMinutes(2)).IsFailure);
        Assert.True(payment.Fail(DomainTestData.Start.AddMinutes(2), "another reason").IsFailure);
        Assert.Single(payment.DomainEvents.OfType<PaymentFailedDomainEvent>());
    }

    [Fact]
    public void Payment_creation_rejects_missing_identity_amount_and_idempotency_key()
    {
        Assert.True(Payment.Create(Guid.Empty, Guid.NewGuid(), Money.Create(1m).Value, "key", DomainTestData.Start).IsFailure);
        Assert.True(Payment.Create(Guid.NewGuid(), Guid.NewGuid(), Money.Zero, "key", DomainTestData.Start).IsFailure);
        Assert.True(Payment.Create(Guid.NewGuid(), Guid.NewGuid(), Money.Create(1m).Value, " ", DomainTestData.Start).IsFailure);
    }

    [Fact]
    public void Money_rounds_to_fils_and_rejects_negative_results()
    {
        Assert.Equal(1.235m, Money.Create(1.2345m).Value.Amount);
        Assert.True(Money.Create(-0.001m).IsFailure);
        Assert.True(Money.Create(1m).Value.Subtract(Money.Create(2m).Value).IsFailure);
    }

    [Fact]
    public void Location_rejects_out_of_range_and_nonfinite_coordinates()
    {
        Assert.True(Location.Create(90, 180).IsSuccess);
        Assert.True(Location.Create(90.001, 0).IsFailure);
        Assert.True(Location.Create(0, double.NaN).IsFailure);
    }
}
