using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Queries.GetDriverDashboard;

public sealed class GetDriverDashboardQueryValidator : AbstractValidator<GetDriverDashboardQuery>
{
    public GetDriverDashboardQueryValidator()
    {
        RuleFor(query => query.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");
    }
}
