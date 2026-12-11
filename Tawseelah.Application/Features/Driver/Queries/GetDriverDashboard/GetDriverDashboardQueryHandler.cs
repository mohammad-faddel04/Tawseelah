using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Driver.Queries.GetDriverDashboard;

internal sealed class GetDriverDashboardQueryHandler
    : IQueryHandler<GetDriverDashboardQuery, DriverDashboardResponse>
{
    private readonly IDriverReadPort _driverReadPort;

    public GetDriverDashboardQueryHandler(IDriverReadPort driverReadPort)
    {
        _driverReadPort = driverReadPort;
    }

    public async Task<Result<DriverDashboardResponse>> Handle(
        GetDriverDashboardQuery request,
        CancellationToken cancellationToken)
    {
        var dashboard = await _driverReadPort.GetDashboardAsync(
            request.DriverId,
            cancellationToken);
        if (dashboard is null)
            return Result.Failure<DriverDashboardResponse>(
                "Driver not found.",
                ResultErrorType.NotFound);

        return Result.Success(dashboard);
    }
}
