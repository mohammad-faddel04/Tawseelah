using Tawseelah.Application.Abstractions;
namespace Tawseelah.Application.Features.Rides.Commands.StartRide;
public sealed record StartRideCommand(Guid RideId) : ICommand;