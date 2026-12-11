using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Command.CreateDriver;

public sealed class CreateDriverCommandValidator : AbstractValidator<CreateDriverCommand>
{
    public CreateDriverCommandValidator()
    {
        RuleFor(command => command.AuthId)
            .NotEmpty().WithMessage("Identity ID is required.");

        RuleFor(command => command.FirstName)
            .NotEmpty().WithMessage("First name is required.");

        RuleFor(command => command.LastName)
            .NotEmpty().WithMessage("Last name is required.");

        RuleFor(command => command.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.");

        RuleFor(command => command.VehicleId)
            .NotEmpty().WithMessage("Vehicle ID is required.");
    }
}
