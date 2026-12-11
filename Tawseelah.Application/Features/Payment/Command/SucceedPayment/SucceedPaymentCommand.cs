using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Payment.Command.SucceedPayment;

public sealed record SucceedPaymentCommand(Guid RideId, string ProviderReference) : ICommand;
