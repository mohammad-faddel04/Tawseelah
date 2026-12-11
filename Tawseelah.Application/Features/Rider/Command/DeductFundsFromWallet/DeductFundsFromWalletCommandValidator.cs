using FluentValidation;

namespace Tawseelah.Application.Features.Rider.Command.DeductFundsFromWallet;

public sealed class DeductFundsFromWalletCommandValidator : AbstractValidator<DeductFundsFromWalletCommand>
{
    public DeductFundsFromWalletCommandValidator()
    {
        RuleFor(command => command.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");

        RuleFor(command => command.Amount)
            .GreaterThan(0m).WithMessage("Amount must be greater than zero.");
    }
}
