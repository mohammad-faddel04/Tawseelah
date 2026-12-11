using FluentValidation;

namespace Tawseelah.Application.Features.Payment.Command.CreatePayment;

public sealed class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty().WithMessage("Ride ID is required.");

        RuleFor(command => command.IdempotencyKey)
            .NotEmpty().WithMessage("An idempotency key is required.")
            .MaximumLength(100).WithMessage("The idempotency key cannot exceed 100 characters.");
    }
}
