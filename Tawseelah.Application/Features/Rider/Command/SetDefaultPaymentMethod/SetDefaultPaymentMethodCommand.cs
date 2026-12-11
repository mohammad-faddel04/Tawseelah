using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rider.Command.SetDefaultPaymentMethod;

public sealed record SetDefaultPaymentMethodCommand(
    Guid RiderId,
    Guid PaymentMethodId) : ICommand;
