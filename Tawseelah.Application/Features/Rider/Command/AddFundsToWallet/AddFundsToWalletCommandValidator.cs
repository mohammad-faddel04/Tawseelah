using FluentValidation;

namespace Tawseelah.Application.Features.Rider.Command.AddFundsToWallet;

public sealed class AddFundsToWalletCommandValidator : AbstractValidator<AddFundsToWalletCommand>
{
    public AddFundsToWalletCommandValidator()
    {
        RuleFor(command => command.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");

        RuleFor(command => command.Amount)
            .GreaterThan(0m).WithMessage("Amount must be greater than zero.");
    }
}
