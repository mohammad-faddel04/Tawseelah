using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Driver.Command.UpdateComplianceDocuments;

public sealed record UpdateComplianceDocumentsCommand(
    Guid DriverId,
    DateTimeOffset LicenseExpiryDate,
    DateTimeOffset InsuranceExpiryDate) : ICommand;
