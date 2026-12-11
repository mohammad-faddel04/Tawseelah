using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;

namespace Tawseelah.Application.Features.Driver.Queries.GetOnlineDrivers;

public sealed record GetOnlineDriversQuery : IQuery<IReadOnlyList<DriverResponse>>;
