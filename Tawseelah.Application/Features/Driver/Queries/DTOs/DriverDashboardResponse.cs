using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.Driver.Queries.DTOs;

public sealed record DriverDashboardResponse(
    Guid DriverId,
    string FirstName,
    string LastName,
    string PhoneNumber,
    bool IsActive,
    DriverStatus Status,
    double AverageRating,
    decimal EarningsBalance,
    string Currency,
    DateTimeOffset? LicenseExpiryDate,
    DateTimeOffset? InsuranceExpiryDate,
    DriverLocationResponse? CurrentLocation,
    DriverVehicleResponse? Vehicle);

public sealed record DriverLocationResponse(
    double Latitude,
    double Longitude,
    DateTimeOffset? UpdatedAt);

public sealed record DriverVehicleResponse(
    Guid VehicleId,
    string Make,
    string Model,
    string LicensePlate,
    string Color,
    string CategoryName);
