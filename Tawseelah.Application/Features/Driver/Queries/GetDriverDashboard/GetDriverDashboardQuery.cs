using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Queries.DTOs;

namespace Tawseelah.Application.Features.Driver.Queries.GetDriverDashboard;

public sealed record GetDriverDashboardQuery(Guid DriverId)
    : IQuery<DriverDashboardResponse>;
