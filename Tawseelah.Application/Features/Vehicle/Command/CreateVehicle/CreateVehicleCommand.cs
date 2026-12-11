using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Vehicle.Command.CreateVehicle;

public sealed record CreateVehicleCommand(
    Guid VehicleCategoryId,
    string Make,
    string Model,
    string LicensePlate,
    string Color) : ICommand<Guid>;
