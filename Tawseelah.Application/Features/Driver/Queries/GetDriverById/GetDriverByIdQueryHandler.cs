using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Driver.Queries.GetDriverById;

internal sealed class GetDriverByIdQueryHandler
    : IQueryHandler<GetDriverByIdQuery, DriverResponse>
{
    private readonly IDriverRepository _driverRepository;

    public GetDriverByIdQueryHandler(IDriverRepository driverRepository)
    {
        _driverRepository = driverRepository;
    }

    public async Task<Result<DriverResponse>> Handle(
        GetDriverByIdQuery request,
        CancellationToken cancellationToken)
    {
        var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);

        if (driver is null)
            return Result.Failure<DriverResponse>("Driver not found.", ResultErrorType.NotFound);

        return Result.Success(DriverResponseMapper.Map(driver));
    }
}
