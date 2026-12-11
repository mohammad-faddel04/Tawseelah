using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rides.Commands.RateRide;

public sealed record RateRideCommand(Guid RideId, int Stars) : ICommand<Guid>;
