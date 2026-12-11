using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Infrastructure.External;

internal sealed class MockPaymentGateway : IPaymentGateway
{
    private readonly PaymentOptions _options;
    private readonly ILogger<MockPaymentGateway> _logger;
    private readonly ConcurrentDictionary<string, PaymentGatewayResult> _captures =
        new(StringComparer.Ordinal);

    public MockPaymentGateway(
        IOptions<PaymentOptions> options,
        ILogger<MockPaymentGateway> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public Task<PaymentGatewayResult> CaptureAsync(
        Guid rideId,
        Money amount,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var failure = new PaymentGatewayResult(
                false,
                null,
                "Idempotency key is required.");
            LogCaptureAttempt(rideId, amount, idempotencyKey, failure);
            return Task.FromResult(failure);
        }

        ArgumentNullException.ThrowIfNull(amount);

        var cacheKey = idempotencyKey.Trim();
        var result = _captures.GetOrAdd(cacheKey, key =>
        {
            if (key.Contains("fail", StringComparison.OrdinalIgnoreCase))
                return new PaymentGatewayResult(false, null, "Simulated payment gateway decline.");

            if (amount.Amount <= 0m)
                return new PaymentGatewayResult(false, null, "Capture amount must be greater than zero.");

            if (amount.Amount > 1000m)
                return new PaymentGatewayResult(
                    false,
                    null,
                    "Insufficient funds (simulated limit exceeded).");

            return new PaymentGatewayResult(
                true,
                $"mock_cap_{Guid.NewGuid():N}",
                null);
        });

        LogCaptureAttempt(rideId, amount, cacheKey, result);
        return Task.FromResult(result);
    }

    private void LogCaptureAttempt(
        Guid rideId,
        Money amount,
        string idempotencyKey,
        PaymentGatewayResult result)
    {
        _logger.LogInformation(
            "Payment capture attempted. Provider={Provider}, RideId={RideId}, Amount={Amount}, IdempotencyKey={IdempotencyKey}, Succeeded={Succeeded}, ProviderReference={ProviderReference}, Error={Error}",
            _options.Provider,
            rideId,
            amount?.Amount,
            idempotencyKey,
            result.Succeeded,
            result.ProviderReference,
            result.Error);
    }
}
