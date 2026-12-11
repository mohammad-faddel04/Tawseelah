using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Command.UpdatePhoneNumber;

public sealed class UpdatePhoneNumberCommandValidator : AbstractValidator<UpdatePhoneNumberCommand>
{
    public UpdatePhoneNumberCommandValidator()
    {
        RuleFor(command => command.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");

        RuleFor(command => command.NewPhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.");
    }
}
