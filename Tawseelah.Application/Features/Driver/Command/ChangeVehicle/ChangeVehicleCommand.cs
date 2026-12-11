using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Driver.Command.ChangeVehicle;

public sealed record ChangeVehicleCommand(Guid DriverId, Guid NewVehicleId) : ICommand;
