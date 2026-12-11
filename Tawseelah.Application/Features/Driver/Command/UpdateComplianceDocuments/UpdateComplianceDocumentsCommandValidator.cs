using FluentValidation;

namespace Tawseelah.Application.Features.Driver.Command.UpdateComplianceDocuments;

public sealed class UpdateComplianceDocumentsCommandValidator
    : AbstractValidator<UpdateComplianceDocumentsCommand>
{
    public UpdateComplianceDocumentsCommandValidator()
    {
        RuleFor(command => command.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");
    }
}
