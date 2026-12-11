using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rider.Command.AddPaymentMethod;

public sealed record AddPaymentMethodCommand(
    Guid RiderId,
    string Token,
    string Last4Digits) : ICommand;
