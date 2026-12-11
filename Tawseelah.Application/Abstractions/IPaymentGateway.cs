using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Abstractions;

public sealed record PaymentGatewayResult(bool Succeeded, string? ProviderReference, string? Error);

public interface IPaymentGateway
{
    Task<PaymentGatewayResult> CaptureAsync(
        Guid rideId,
        Money amount,
        string idempotencyKey,
        CancellationToken cancellationToken = default);
}
