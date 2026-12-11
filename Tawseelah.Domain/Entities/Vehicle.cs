using Tawseelah.Domain.Shared;
using Tawseelah.Domain.Events;

namespace Tawseelah.Domain.Entities;

public sealed class Vehicle : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid VehicleCategoryId { get; private set; }
    public string Make { get; private set; } = null!;
    public string Model { get; private set; } = null!;
    public string LicensePlate { get; private set; } = null!;
    public string Color { get; private set; } = null!;

    private Vehicle()
    {
    }

    private Vehicle(Guid vehicleCategoryId, string make, string model, string licensePlate, string color)
    {
        Id = Guid.NewGuid();
        VehicleCategoryId = vehicleCategoryId;
        Make = make;
        Model = model;
        LicensePlate = licensePlate;
        Color = color;
    }

    public static Result<Vehicle> Create(
        Guid vehicleCategoryId,
        string make,
        string model,
        string licensePlate,
        string color,
        DateTimeOffset createdAt)
    {
        if (vehicleCategoryId == Guid.Empty)
            return Result.Failure<Vehicle>("Vehicle category ID cannot be empty.");

        if (string.IsNullOrWhiteSpace(make))
            return Result.Failure<Vehicle>("Vehicle make cannot be empty.");

        if (string.IsNullOrWhiteSpace(model))
            return Result.Failure<Vehicle>("Vehicle model cannot be empty.");

        if (string.IsNullOrWhiteSpace(licensePlate))
            return Result.Failure<Vehicle>("License plate cannot be empty.");

        if (string.IsNullOrWhiteSpace(color))
            return Result.Failure<Vehicle>("Vehicle color cannot be empty.");

        var vehicle = new Vehicle(vehicleCategoryId, make, model, licensePlate, color);
        vehicle.AddDomainEvent(new VehicleCreatedDomainEvent(vehicle.Id, vehicle.VehicleCategoryId, createdAt));
        return Result.Success(vehicle);
    }
}