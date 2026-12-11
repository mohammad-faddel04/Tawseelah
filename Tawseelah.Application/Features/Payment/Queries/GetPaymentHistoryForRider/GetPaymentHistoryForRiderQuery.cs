using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Payment.Queries.DTOs;

namespace Tawseelah.Application.Features.Payment.Queries.GetPaymentHistoryForRider;

public sealed record GetPaymentHistoryForRiderQuery(Guid RiderId)
    : IQuery<IReadOnlyList<PaymentResponse>>;
