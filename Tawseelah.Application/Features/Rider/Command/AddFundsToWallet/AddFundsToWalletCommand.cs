using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rider.Command.AddFundsToWallet;

public sealed record AddFundsToWalletCommand(Guid RiderId, decimal Amount) : ICommand;
