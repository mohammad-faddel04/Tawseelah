using Tawseelah.Application.Abstractions;
namespace Tawseelah.Application.Features.Rides.Commands.DriverArrive;
public sealed record DriverArriveCommand(Guid RideId) : ICommand;