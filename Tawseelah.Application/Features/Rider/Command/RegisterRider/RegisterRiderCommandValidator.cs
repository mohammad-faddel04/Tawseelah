using FluentValidation;

namespace Tawseelah.Application.Features.Rider.Command.RegisterRider;

public sealed class RegisterRiderCommandValidator : AbstractValidator<RegisterRiderCommand>
{
    public RegisterRiderCommandValidator()
    {
        RuleFor(command => command.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");

        RuleFor(command => command.FirstName)
            .NotEmpty().WithMessage("First name is required.");

        RuleFor(command => command.LastName)
            .NotEmpty().WithMessage("Last name is required.");

        RuleFor(command => command.Email)
            .NotEmpty().WithMessage("Email is required.");

        RuleFor(command => command.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.");
    }
}
