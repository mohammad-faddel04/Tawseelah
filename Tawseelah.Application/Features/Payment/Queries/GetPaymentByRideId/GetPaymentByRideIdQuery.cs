using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Payment.Queries.DTOs;

namespace Tawseelah.Application.Features.Payment.Queries.GetPaymentByRideId;

public sealed record GetPaymentByRideIdQuery(Guid RideId) : IQuery<PaymentResponse>;
