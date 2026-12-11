using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.SupportTicket.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.SupportTicket.Queries.GetSupportTicketsByRide;

internal sealed class GetSupportTicketsByRideQueryHandler
    : IQueryHandler<GetSupportTicketsByRideQuery, IReadOnlyList<SupportTicketResponse>>
{
    private readonly ISupportTicketRepository _supportTicketRepository;
    private readonly IRideRepository _rideRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetSupportTicketsByRideQueryHandler(
        ISupportTicketRepository supportTicketRepository,
        IRideRepository rideRepository,
        ICurrentUserService currentUserService)
    {
        _supportTicketRepository = supportTicketRepository;
        _rideRepository = rideRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<IReadOnlyList<SupportTicketResponse>>> Handle(
        GetSupportTicketsByRideQuery request,
        CancellationToken cancellationToken)
    {
        var ride = await _rideRepository.GetByIdAsync(request.RideId, cancellationToken);
        if (ride is null)
        {
            return Result.Failure<IReadOnlyList<SupportTicketResponse>>(
                "Ride not found.",
                ResultErrorType.NotFound);
        }

        if (!_currentUserService.IsInRole("Admin") &&
            ride.RiderId != _currentUserService.UserId &&
            ride.DriverId != _currentUserService.UserId)
        {
            return Result.Failure<IReadOnlyList<SupportTicketResponse>>(
                "You are not allowed to access support tickets for this ride.",
                ResultErrorType.Forbidden);
        }

        var tickets = await _supportTicketRepository.GetByRideIdAsync(
            request.RideId,
            cancellationToken);
        IReadOnlyList<SupportTicketResponse> response = tickets
            .Select(SupportTicketResponseMapper.Map)
            .ToArray();

        return Result.Success(response);
    }
}
