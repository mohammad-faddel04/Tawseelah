using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Queries.DTOs;

namespace Tawseelah.Application.Features.Rider.Queries.GetRiderWalletOverview;

public sealed record GetRiderWalletOverviewQuery(Guid RiderId)
    : IQuery<RiderWalletOverviewResponse>;
