using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rider.Command.DeductFundsFromWallet;

public sealed record DeductFundsFromWalletCommand(Guid RiderId, decimal Amount) : ICommand;
