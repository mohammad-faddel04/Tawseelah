using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Driver.Queries.GetOnlineDrivers;

internal sealed class GetOnlineDriversQueryHandler
    : IQueryHandler<GetOnlineDriversQuery, IReadOnlyList<DriverResponse>>
{
    private readonly IDriverRepository _driverRepository;

    public GetOnlineDriversQueryHandler(IDriverRepository driverRepository)
    {
        _driverRepository = driverRepository;
    }

    public async Task<Result<IReadOnlyList<DriverResponse>>> Handle(
        GetOnlineDriversQuery request,
        CancellationToken cancellationToken)
    {
        var drivers = await _driverRepository.GetOnlineAsync(cancellationToken);
        IReadOnlyList<DriverResponse> response = drivers
            .Select(DriverResponseMapper.Map)
            .ToArray();

        return Result.Success(response);
    }
}
