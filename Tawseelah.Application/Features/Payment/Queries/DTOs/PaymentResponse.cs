using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.Payment.Queries.DTOs;

public sealed record PaymentResponse(
    Guid PaymentId,
    Guid RideId,
    Guid RiderId,
    decimal Amount,
    string Currency,
    PaymentStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? SettledAt,
    string? ProviderReference);
