using Tawseelah.Domain.Shared;
using Tawseelah.Domain.Events;

namespace Tawseelah.Domain.Entities;

public sealed class VehicleCategory : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public Money BaseFare { get; private set; } = null!;
    public Money PricePerKm { get; private set; } = null!;
    public Money PricePerMinute { get; private set; } = null!;
    
    // Admins can turn a category on or off!
    public bool IsActive { get; private set; } 

    // Constructor for when the Admin creates a new category
    private VehicleCategory()
    {
    }

    private VehicleCategory(string name, Money baseFare, Money pricePerKm, Money pricePerMinute)
    {
        Id = Guid.NewGuid();
        Name = name;
        BaseFare = baseFare;
        PricePerKm = pricePerKm;
        PricePerMinute = pricePerMinute;
        IsActive = true; 
    }

    public static Result<VehicleCategory> Create(
        string name,
        Money baseFare,
        Money pricePerKm,
        Money pricePerMinute,
        DateTimeOffset createdAt)
    {
        ArgumentNullException.ThrowIfNull(baseFare);
        ArgumentNullException.ThrowIfNull(pricePerKm);
        ArgumentNullException.ThrowIfNull(pricePerMinute);

        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<VehicleCategory>("Category name cannot be empty.");

        var category = new VehicleCategory(name, baseFare, pricePerKm, pricePerMinute);
        category.AddDomainEvent(new VehicleCategoryCreatedDomainEvent(category.Id, createdAt));
        return Result.Success(category);
    }

    public Result EnsureAvailable()
    {
        return IsActive
            ? Result.Success()
            : Result.Failure("Vehicle category is unavailable.");
    }

    // Fail-fast method for Admins to safely update the price during holidays/surges
    public Result UpdatePricing(
        Money newBaseFare,
        Money newPricePerKm,
        Money newPricePerMinute,
        DateTimeOffset timestamp)
    {
        if (newBaseFare is null || newPricePerKm is null || newPricePerMinute is null)
            return Result.Failure("Pricing values cannot be null.");

        BaseFare = newBaseFare;
        PricePerKm = newPricePerKm;
        PricePerMinute = newPricePerMinute;
        AddDomainEvent(new VehicleCategoryPricingUpdatedDomainEvent(
            Id, newBaseFare, newPricePerKm, newPricePerMinute, timestamp));
        return Result.Success();
    }

    // Methods for Admins to easily hide/show the category on the Rider app with no need
    //to stop the server
    public Result Deactivate(DateTimeOffset timestamp)
    {
        if (!IsActive)
            return Result.Success();

        IsActive = false;
        AddDomainEvent(new VehicleCategoryDeactivatedDomainEvent(Id, timestamp));
        return Result.Success();
    }

    public Result Activate(DateTimeOffset timestamp)
    {
        if (IsActive)
            return Result.Success();

        IsActive = true;
        AddDomainEvent(new VehicleCategoryActivatedDomainEvent(Id, timestamp));
        return Result.Success();
    }
}