using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;

namespace Tawseelah.Application.Features.Driver.Queries.GetActiveRideForDriver;

public sealed record GetActiveRideForDriverQuery(Guid DriverId)
    : IQuery<DriverActiveRideResponse?>;
