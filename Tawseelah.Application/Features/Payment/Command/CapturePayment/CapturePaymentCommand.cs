using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Payment.Queries.DTOs;

namespace Tawseelah.Application.Features.Payment.Command.CapturePayment;

public sealed record CapturePaymentCommand(Guid RideId) : ICommand<PaymentResponse>;
