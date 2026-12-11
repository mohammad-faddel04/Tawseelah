using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Payment.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Payment.Queries.GetPaymentByRideId;

internal sealed class GetPaymentByRideIdQueryHandler
    : IQueryHandler<GetPaymentByRideIdQuery, PaymentResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IRideRepository _rideRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetPaymentByRideIdQueryHandler(
        IPaymentRepository paymentRepository,
        IRideRepository rideRepository,
        ICurrentUserService currentUserService)
    {
        _paymentRepository = paymentRepository;
        _rideRepository = rideRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PaymentResponse>> Handle(
        GetPaymentByRideIdQuery request,
        CancellationToken cancellationToken)
    {
        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);
        if (ride is null)
        {
            return Result.Failure<PaymentResponse>(
                "Ride not found.",
                ResultErrorType.NotFound);
        }

        if (!_currentUserService.IsInRole("Admin") &&
            ride.RiderId != _currentUserService.UserId)
        {
            return Result.Failure<PaymentResponse>(
                "You are not allowed to access payment details for this ride.",
                ResultErrorType.Forbidden);
        }

        var payment = await _paymentRepository.GetByRideIdAsync(request.RideId, cancellationToken);

        if (payment is null)
            return Result.Failure<PaymentResponse>(
                "Payment not found for ride.",
                ResultErrorType.NotFound);

        return Result.Success(PaymentResponseMapper.Map(payment));
    }
}
