using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rides.Commands.CompleteRide;

public sealed record CompleteRideCommand(Guid RideId) : ICommand;
