using FluentValidation;

namespace Tawseelah.Application.Features.Rider.Queries.GetRiderWalletOverview;

public sealed class GetRiderWalletOverviewQueryValidator
    : AbstractValidator<GetRiderWalletOverviewQuery>
{
    public GetRiderWalletOverviewQueryValidator()
    {
        RuleFor(query => query.RiderId)
            .NotEmpty().WithMessage("Rider ID is required.");
    }
}
