using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Driver.Command.UpdateDriverLocation;

public sealed record UpdateDriverLocationCommand(
    Guid DriverId,
    double Latitude,
    double Longitude) : ICommand;
