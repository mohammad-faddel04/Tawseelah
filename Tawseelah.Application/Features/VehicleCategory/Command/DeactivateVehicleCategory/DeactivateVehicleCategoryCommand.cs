using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.VehicleCategory.Command.DeactivateVehicleCategory;

public sealed record DeactivateVehicleCategoryCommand(Guid VehicleCategoryId) : ICommand;
