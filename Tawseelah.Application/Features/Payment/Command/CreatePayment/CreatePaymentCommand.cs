using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Payment.Command.CreatePayment;

public sealed record CreatePaymentCommand(
    Guid RideId,
    string IdempotencyKey) : ICommand<Guid>;
