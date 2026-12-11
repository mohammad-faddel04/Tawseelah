using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
namespace Tawseelah.Application.Features.Driver.Command.GoOffline;
internal sealed class GoOfflineCommandHandler : ICommandHandler<GoOfflineCommand>
{
    private readonly IDriverRepository _driverRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDriverLocationCache _driverLocationCache;
    private readonly TimeProvider _timeProvider;

    public GoOfflineCommandHandler(
        IDriverRepository driverRepository,
        IUnitOfWork unitOfWork,
        IDriverLocationCache driverLocationCache,
        TimeProvider timeProvider)
    {
        _driverRepository = driverRepository;
        _unitOfWork = unitOfWork;
        _driverLocationCache = driverLocationCache;
        _timeProvider = timeProvider;
    }

    public async Task<Result> Handle(GoOfflineCommand request, CancellationToken cancellationToken)
    {
        var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
        if (driver == null)
        {
            return Result.Failure("Driver not found.", ResultErrorType.NotFound);
        }
        var timestamp = _timeProvider.GetUtcNow();
        var result = driver.SetOffline(timestamp);
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        //Cleanup Redis (Remove them from the live map)
        await _driverLocationCache.RemoveLocationAsync(driver.Id, cancellationToken);

        

        return Result.Success();
    }
}