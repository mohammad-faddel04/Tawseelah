using FluentValidation;

namespace Tawseelah.Application.Features.Rider.Command.SetDefaultPaymentMethod;

public sealed class SetDefaultPaymentMethodCommandValidator : AbstractValidator<SetDefaultPaymentMethodCommand>
{
    public SetDefaultPaymentMethodCommandValidator()
    {
        RuleFor(command => command.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");

        RuleFor(command => command.PaymentMethodId)
            .NotEmpty().WithMessage("Payment method ID is required.");
    }
}
