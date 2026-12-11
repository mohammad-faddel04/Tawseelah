using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.VehicleCategory.Command.CreateVehicleCategory;

public sealed record CreateVehicleCategoryCommand(
    string Name,
    decimal BaseFare,
    decimal PricePerKm,
    decimal PricePerMinute) : ICommand<Guid>;
