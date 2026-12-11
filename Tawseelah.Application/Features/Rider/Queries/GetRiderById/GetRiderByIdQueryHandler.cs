using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rider.Queries.GetRiderById;

internal sealed class GetRiderByIdQueryHandler
    : IQueryHandler<GetRiderByIdQuery, RiderResponse>
{
    private readonly IRiderRepository _riderRepository;

    public GetRiderByIdQueryHandler(IRiderRepository riderRepository)
    {
        _riderRepository = riderRepository;
    }

    public async Task<Result<RiderResponse>> Handle(
        GetRiderByIdQuery request,
        CancellationToken cancellationToken)
    {
        var rider = await _riderRepository.GetByIdAsync(request.RiderId, cancellationToken);

        if (rider is null)
            return Result.Failure<RiderResponse>("Rider not found.", ResultErrorType.NotFound);

        return Result.Success(new RiderResponse(
            rider.Id,
            rider.FirstName,
            rider.LastName,
            rider.Email,
            rider.PhoneNumber,
            rider.IsActive,
            rider.AverageRating));
    }
}
