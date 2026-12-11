using FluentValidation;

namespace Tawseelah.Application.Features.Rider.Command.AddPaymentMethod;

public sealed class AddPaymentMethodCommandValidator : AbstractValidator<AddPaymentMethodCommand>
{
    public AddPaymentMethodCommandValidator()
    {
        RuleFor(command => command.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");

        RuleFor(command => command.Token)
            .NotEmpty().WithMessage("Payment token is required.");

        RuleFor(command => command.Last4Digits)
            .NotEmpty().WithMessage("Last four digits are required.")
            .Matches("^[0-9]{4}$")
            .WithMessage("Last four digits must contain exactly four digits.");
    }
}
