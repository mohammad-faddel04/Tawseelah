using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Command.UpdateDriverLocation;

public sealed class UpdateDriverLocationCommandValidator : AbstractValidator<UpdateDriverLocationCommand>
{
    public UpdateDriverLocationCommandValidator()
    {
        RuleFor(command => command.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");
    }
}
