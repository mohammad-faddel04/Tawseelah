using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.Driver.Queries.DTOs;

public sealed record DriverResponse(
    Guid DriverId,
    string FirstName,
    string LastName,
    string PhoneNumber,
    Guid VehicleId,
    bool IsActive,
    DriverStatus Status,
    double AverageRating,
    decimal EarningsBalance,
    string Currency,
    DateTimeOffset? LicenseExpiryDate,
    DateTimeOffset? InsuranceExpiryDate,
    DriverLocationResponse? CurrentLocation);
