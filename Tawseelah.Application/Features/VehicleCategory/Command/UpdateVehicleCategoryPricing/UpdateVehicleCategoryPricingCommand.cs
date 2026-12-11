using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.VehicleCategory.Command.UpdateVehicleCategoryPricing;

public sealed record UpdateVehicleCategoryPricingCommand(
    Guid VehicleCategoryId,
    decimal BaseFare,
    decimal PricePerKm,
    decimal PricePerMinute) : ICommand;
