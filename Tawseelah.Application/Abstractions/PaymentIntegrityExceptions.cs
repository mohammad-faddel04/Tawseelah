namespace Tawseelah.Application.Abstractions;

public sealed class DuplicatePaymentIdempotencyKeyException(Exception innerException)
    : Exception("A payment already uses this idempotency key.", innerException);

public sealed class PaymentRideConflictException(Exception innerException)
    : Exception("A payment already exists for this ride.", innerException);
