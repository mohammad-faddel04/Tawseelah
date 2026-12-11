using FluentValidation;

namespace Tawseelah.Application.Features.Payment.Command.SucceedPayment;

public sealed class SucceedPaymentCommandValidator : AbstractValidator<SucceedPaymentCommand>
{
    public SucceedPaymentCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty().WithMessage("Ride ID is required.");

        RuleFor(command => command.ProviderReference)
            .NotEmpty().WithMessage("Provider reference is required.");
    }
}
