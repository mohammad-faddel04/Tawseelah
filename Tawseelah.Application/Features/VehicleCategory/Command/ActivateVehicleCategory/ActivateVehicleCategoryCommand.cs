using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.VehicleCategory.Command.ActivateVehicleCategory;

public sealed record ActivateVehicleCategoryCommand(Guid VehicleCategoryId) : ICommand;
