using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;

namespace Tawseelah.Application.Features.Driver.Queries.GetDriverById;

public sealed record GetDriverByIdQuery(Guid DriverId) : IQuery<DriverResponse>;
