using FluentValidation;

namespace Tawseelah.Application.Features.Rides.Commands.MarkRiderNoShow;

public sealed class MarkRiderNoShowCommandValidator : AbstractValidator<MarkRiderNoShowCommand>
{
    public MarkRiderNoShowCommandValidator()
    {
        RuleFor(command => command.RideId)
            .NotEmpty();

    }
}
