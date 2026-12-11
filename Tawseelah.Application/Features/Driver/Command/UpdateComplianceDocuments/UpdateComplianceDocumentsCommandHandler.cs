using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Driver.Command.UpdateComplianceDocuments;

internal sealed class UpdateComplianceDocumentsCommandHandler
    : ICommandHandler<UpdateComplianceDocumentsCommand>
{
    private readonly IDriverRepository _driverRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateComplianceDocumentsCommandHandler(
        IDriverRepository driverRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _driverRepository = driverRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateComplianceDocumentsCommand request,
        CancellationToken cancellationToken)
    {
        var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
        if (driver is null)
            return Result.Failure("Driver not found.", ResultErrorType.NotFound);

        var result = driver.UpdateComplianceDocuments(
            request.LicenseExpiryDate,
            request.InsuranceExpiryDate,
            _timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
