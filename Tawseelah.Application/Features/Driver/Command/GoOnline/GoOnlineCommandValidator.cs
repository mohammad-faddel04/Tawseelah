using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Command.GoOnline;

public sealed class GoOnlineCommandValidator : AbstractValidator<GoOnlineCommand>
{
    public GoOnlineCommandValidator()
    {
        RuleFor(command => command.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");
    }
}
