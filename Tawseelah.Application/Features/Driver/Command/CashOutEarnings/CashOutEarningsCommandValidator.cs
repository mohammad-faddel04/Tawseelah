using FluentValidation;
namespace Tawseelah.Application.Features.Driver.Command.CashOutEarnings;
public sealed class CashOutEarningsCommandValidator : AbstractValidator<CashOutEarningsCommand>
{
    public CashOutEarningsCommandValidator()
    {
        RuleFor(x => x.DriverId)
            .NotEmpty().WithMessage("DriverId is required.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be a positive value.");

        RuleFor(x => x.Currency)
        .NotEmpty().WithMessage("Currency is required.")
        .Length(3).WithMessage("Currency must be exactly 3 characters (e.g., JOD, USD).");
    }
}