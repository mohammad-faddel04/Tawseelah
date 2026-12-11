using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.Services;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Features.Rides.Commands.RequestRide;

internal sealed class RequestRideCommandHandler : ICommandHandler<RequestRideCommand, Guid>
{
    private readonly IRideRepository _rideRepository;
    private readonly IVehicleCategoryRepository _categoryRepository;
    private readonly IRoutingService _routingService;
    private readonly IFareCalculator _fareCalculator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRiderRepository _riderRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly TimeProvider _timeProvider;

    public RequestRideCommandHandler(
        IRideRepository rideRepository, 
        IVehicleCategoryRepository categoryRepository,
        IRoutingService routingService,
        IFareCalculator fareCalculator,
        IUnitOfWork unitOfWork,
        IRiderRepository riderRepository,
        ICurrentUserService currentUserService,
        TimeProvider timeProvider)
    {
        _rideRepository = rideRepository;
        _categoryRepository = categoryRepository;
        _routingService = routingService;
        _fareCalculator = fareCalculator;
        _unitOfWork = unitOfWork;
        _riderRepository = riderRepository;
        _currentUserService = currentUserService;
        _timeProvider = timeProvider;
    }

    public async Task<Result<Guid>> Handle(RequestRideCommand request, CancellationToken cancellationToken)
    {
        var riderId = _currentUserService.UserId;
        if (riderId is null)
        {
            return Result.Failure<Guid>(
                "An authenticated user is required.",
                ResultErrorType.Unauthorized);
        }

        var rider = await _riderRepository.GetByIdAsync(riderId.Value, cancellationToken);
        if (rider is null)
            return Result.Failure<Guid>("Rider not found.", ResultErrorType.NotFound);

        var activeRide = await _rideRepository.GetActiveRideByRiderIdAsync(riderId.Value, cancellationToken);
        var riderValidation = rider.ValidateCanRequestRide(activeRide is not null);
        if (riderValidation.IsFailure)
            return Result.Failure<Guid>(riderValidation.Error, riderValidation.ErrorType);

        var category = await _categoryRepository.GetByIdAsync(request.RequestedCategoryId, cancellationToken);
        if (category is null)
            return Result.Failure<Guid>("Vehicle category is unavailable.", ResultErrorType.NotFound);

        var categoryValidation = category.EnsureAvailable();
        if (categoryValidation.IsFailure)
            return Result.Failure<Guid>(categoryValidation.Error);

        var pickupResult = Location.Create(request.PickupLatitude, request.PickupLongitude);
        if (pickupResult.IsFailure)
            return Result.Failure<Guid>(pickupResult.Error);

        var dropoffResult = Location.Create(request.DropoffLatitude, request.DropoffLongitude);
        if (dropoffResult.IsFailure)
            return Result.Failure<Guid>(dropoffResult.Error);

        var routeEstimate = await _routingService.GetRouteEstimateAsync(
            pickupResult.Value,
            dropoffResult.Value,
            cancellationToken);

        var fareResult = _fareCalculator.CalculateFare(
            baseFare: category.BaseFare,
            pricePerKm: category.PricePerKm,
            pricePerMinute: category.PricePerMinute,
            distanceKm: routeEstimate.DistanceInKm,
            durationMinutes: routeEstimate.DurationInMinutes
        );
        if (fareResult.IsFailure)
            return Result.Failure<Guid>(fareResult.Error);

        var rideResult = Ride.Create(
            riderId.Value,
            category.Id,
            request.PickupAddress,
            request.DropoffAddress,
            pickupResult.Value,
            dropoffResult.Value,
            fareResult.Value,
            _timeProvider.GetUtcNow());

        if (rideResult.IsFailure)
            return Result.Failure<Guid>(rideResult.Error);

        var ride = rideResult.Value;

        rider.RegisterRideRequest();
        await _rideRepository.AddAsync(ride, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(ride.Id);
    }
}