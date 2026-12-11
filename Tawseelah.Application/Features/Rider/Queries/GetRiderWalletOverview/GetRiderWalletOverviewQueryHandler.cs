using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rider.Queries.GetRiderWalletOverview;

internal sealed class GetRiderWalletOverviewQueryHandler
    : IQueryHandler<GetRiderWalletOverviewQuery, RiderWalletOverviewResponse>
{
    private readonly IRiderReadPort _riderReadPort;

    public GetRiderWalletOverviewQueryHandler(IRiderReadPort riderReadPort)
    {
        _riderReadPort = riderReadPort;
    }

    public async Task<Result<RiderWalletOverviewResponse>> Handle(
        GetRiderWalletOverviewQuery request,
        CancellationToken cancellationToken)
    {
        var overview = await _riderReadPort.GetWalletOverviewAsync(
            request.RiderId,
            cancellationToken);
        if (overview is null)
            return Result.Failure<RiderWalletOverviewResponse>(
                "Rider not found.",
                ResultErrorType.NotFound);

        return Result.Success(overview);
    }
}
