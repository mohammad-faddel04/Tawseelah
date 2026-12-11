using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Features.Driver.Command.UpdateDriverLocation;

internal sealed class UpdateDriverLocationCommandHandler
    : ICommandHandler<UpdateDriverLocationCommand>
{
    private readonly IDriverRepository _driverRepository;
    private readonly IDriverLocationCache _driverLocationCache;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDriverLocationCommandHandler(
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
        UpdateDriverLocationCommand request,
        CancellationToken cancellationToken)
    {
        var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
        if (driver is null)
            return Result.Failure("Driver not found.", ResultErrorType.NotFound);

        var locationResult = Location.Create(request.Latitude, request.Longitude);
        if (locationResult.IsFailure)
            return Result.Failure(locationResult.Error);

        var timestamp = _timeProvider.GetUtcNow();
        var result = driver.UpdateLocation(locationResult.Value, timestamp);
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _driverLocationCache.UpsertLocationAsync(
            driver.Id,
            locationResult.Value,
            timestamp,
            cancellationToken);
        return Result.Success();
    }
}
