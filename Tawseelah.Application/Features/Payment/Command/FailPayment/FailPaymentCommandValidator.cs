using FluentValidation;

namespace Tawseelah.Application.Features.Payment.Command.FailPayment;

public sealed class FailPaymentCommandValidator : AbstractValidator<FailPaymentCommand>
{
    public FailPaymentCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty().WithMessage("Ride ID is required.");
    }
}
