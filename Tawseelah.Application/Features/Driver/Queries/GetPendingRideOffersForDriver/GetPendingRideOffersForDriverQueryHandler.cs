using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Driver.Queries.GetPendingRideOffersForDriver;

internal sealed class GetPendingRideOffersForDriverQueryHandler
    : IQueryHandler<GetPendingRideOffersForDriverQuery, IReadOnlyList<PendingRideOfferResponse>>
{
    private readonly IDriverReadPort _driverReadPort;

    public GetPendingRideOffersForDriverQueryHandler(IDriverReadPort driverReadPort)
    {
        _driverReadPort = driverReadPort;
    }

    public async Task<Result<IReadOnlyList<PendingRideOfferResponse>>> Handle(
        GetPendingRideOffersForDriverQuery request,
        CancellationToken cancellationToken)
    {
        var offers = await _driverReadPort.GetPendingRideOffersAsync(
            request.DriverId,
            cancellationToken);
        return Result.Success(offers);
    }
}
