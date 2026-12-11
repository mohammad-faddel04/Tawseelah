using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Command.SuspendDriver;

public sealed class SuspendDriverCommandValidator : AbstractValidator<SuspendDriverCommand>
{
    public SuspendDriverCommandValidator()
    {
        RuleFor(command => command.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");
    }
}
