using FluentValidation;

namespace Tawseelah.Application.Features.Payment.Command.CapturePayment;

public sealed class CapturePaymentCommandValidator : AbstractValidator<CapturePaymentCommand>
{
    public CapturePaymentCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty();
    }
}
