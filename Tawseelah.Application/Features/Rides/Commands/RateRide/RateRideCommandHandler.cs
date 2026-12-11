using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Shared;
using DriverEntity = Tawseelah.Domain.Entities.Driver;
using RiderEntity = Tawseelah.Domain.Entities.Rider;

namespace Tawseelah.Application.Features.Rides.Commands.RateRide;

internal sealed class RateRideCommandHandler : ICommandHandler<RateRideCommand, Guid>
{
    private const int MaxConcurrencyAttempts = 3;

    private readonly IRideRepository _rideRepository;
    private readonly IRiderRepository _riderRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public RateRideCommandHandler(
        IRideRepository rideRepository,
        IRiderRepository riderRepository,
        IDriverRepository driverRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _rideRepository = rideRepository;
        _riderRepository = riderRepository;
        _driverRepository = driverRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<Result<Guid>> Handle(RateRideCommand request, CancellationToken cancellationToken)
    {
        var raterId = _currentUserService.UserId;
        if (raterId is null)
        {
            return Result.Failure<Guid>(
                "An authenticated user is required.",
                ResultErrorType.Unauthorized);
        }

        var concurrencyAttempts = 0;

        while (true)
        {
            concurrencyAttempts++;

            try
            {
                return await HandleOnceAsync(request, raterId.Value, cancellationToken);
            }
            catch (OptimisticConcurrencyException)
            {
                _unitOfWork.ClearTrackedChanges();

                if (concurrencyAttempts >= MaxConcurrencyAttempts)
                {
                    return Result.Failure<Guid>(
                        "Ride or driver data changed while rating. Please try again.");
                }
            }
        }
    }

    private async Task<Result<Guid>> HandleOnceAsync(
        RateRideCommand request,
        Guid raterId,
        CancellationToken cancellationToken)
    {
        var ride = await _rideRepository.GetByIdWithRatingsAsync(request.RideId, cancellationToken);
        if (ride is null)
            return Result.Failure<Guid>("Ride not found.", ResultErrorType.NotFound);

        var targetResult = ride.GetRatingTarget(raterId, request.Stars);
        if (targetResult.IsFailure)
            return Result.Failure<Guid>(targetResult.Error);

        RiderEntity? ratedRider = null;
        DriverEntity? ratedDriver = null;
        if (ride.DriverId == targetResult.Value)
        {
            ratedDriver = await _driverRepository.GetByIdAsync(targetResult.Value, cancellationToken);
            if (ratedDriver is null)
                return Result.Failure<Guid>(
                    "The rated driver profile was not found.",
                    ResultErrorType.NotFound);
        }
        else
        {
            ratedRider = await _riderRepository.GetByIdAsync(targetResult.Value, cancellationToken);
            if (ratedRider is null)
                return Result.Failure<Guid>(
                    "The rated rider profile was not found.",
                    ResultErrorType.NotFound);
        }

        var timestamp = _timeProvider.GetUtcNow();
        var ratingResult = ride.AddRating(raterId, request.Stars, timestamp);
        if (ratingResult.IsFailure)
            return Result.Failure<Guid>(ratingResult.Error);

        if (ratedDriver is not null)
        {
            var driverRatingResult = ratedDriver.RecordRating(ratingResult.Value, timestamp);
            if (driverRatingResult.IsFailure)
                return Result.Failure<Guid>(driverRatingResult.Error);
        }

        if (ratedRider is not null)
        {
            var riderRatingResult = ratedRider.RecordRating(ratingResult.Value, timestamp);
            if (riderRatingResult.IsFailure)
                return Result.Failure<Guid>(riderRatingResult.Error);
        }

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateRideRatingException)
        {
            return Result.Failure<Guid>("This participant has already rated this ride.");
        }

        return Result.Success(ratingResult.Value.Id);
    }
}
