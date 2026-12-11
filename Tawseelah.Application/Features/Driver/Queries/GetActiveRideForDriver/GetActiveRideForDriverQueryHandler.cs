using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Driver.Queries.GetActiveRideForDriver;

internal sealed class GetActiveRideForDriverQueryHandler
    : IQueryHandler<GetActiveRideForDriverQuery, DriverActiveRideResponse?>
{
    private readonly IDriverReadPort _driverReadPort;

    public GetActiveRideForDriverQueryHandler(IDriverReadPort driverReadPort)
    {
        _driverReadPort = driverReadPort;
    }

    public async Task<Result<DriverActiveRideResponse?>> Handle(
        GetActiveRideForDriverQuery request,
        CancellationToken cancellationToken)
    {
        var ride = await _driverReadPort.GetActiveRideAsync(
            request.DriverId,
            cancellationToken);
        return Result.Success(ride);
    }
}
