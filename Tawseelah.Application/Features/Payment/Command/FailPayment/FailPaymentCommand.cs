using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Payment.Command.FailPayment;

public sealed record FailPaymentCommand(Guid RideId) : ICommand;
