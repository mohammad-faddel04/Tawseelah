using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Features.Payment.Queries.DTOs;

internal static class PaymentResponseMapper
{
    public static PaymentResponse Map(Tawseelah.Domain.Entities.Payment payment) =>
        new(
            payment.Id,
            payment.RideId,
            payment.RiderId,
            payment.Amount.Amount,
            Money.Currency,
            payment.Status,
            payment.CreatedAt,
            payment.SettledAt,
            payment.ProviderReference);
}
