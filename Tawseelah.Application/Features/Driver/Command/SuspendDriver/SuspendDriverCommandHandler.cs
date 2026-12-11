using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Driver.Command.SuspendDriver;

internal sealed class SuspendDriverCommandHandler : ICommandHandler<SuspendDriverCommand>
{
    private readonly IDriverRepository _driverRepository;
    private readonly IDriverLocationCache _driverLocationCache;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public SuspendDriverCommandHandler(
        IDriverRepository driverRepository,
        IDriverLocationCache driverLocationCache,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _driverRepository = driverRepository;
        _driverLocationCache = driverLocationCache;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        SuspendDriverCommand request,
        CancellationToken cancellationToken)
    {
        var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
        if (driver is null)
            return Result.Failure("Driver not found.", ResultErrorType.NotFound);

        var result = driver.Suspend(_timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _driverLocationCache.RemoveLocationAsync(driver.Id, cancellationToken);
        return Result.Success();
    }
}
