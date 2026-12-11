using FluentValidation;
namespace Tawseelah.Application.Features.Driver.Command.GoOffline;
public sealed class GoOfflineCommandValidator : AbstractValidator<GoOfflineCommand>
{
    public GoOfflineCommandValidator()
    {
        RuleFor(x => x.DriverId)
            .NotEmpty().WithMessage("DriverId is required.");
    }
}