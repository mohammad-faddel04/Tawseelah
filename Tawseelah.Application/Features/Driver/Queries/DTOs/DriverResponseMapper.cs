namespace Tawseelah.Application.Features.Driver.Queries.DTOs;

internal static class DriverResponseMapper
{
    public static DriverResponse Map(Tawseelah.Domain.Entities.Driver driver) =>
        new(
            driver.Id,
            driver.FirstName,
            driver.LastName,
            driver.PhoneNumber,
            driver.VehicleId,
            driver.IsActive,
            driver.Status,
            driver.AverageRating,
            driver.EarningsBalance.Amount,
            driver.EarningsBalance.CurrencyCode,
            driver.LicenseExpiryDate,
            driver.InsuranceExpiryDate,
            driver.CurrentLocation is null
                ? null
                : new DriverLocationResponse(
                    driver.CurrentLocation.Latitude,
                    driver.CurrentLocation.Longitude,
                    driver.LocationUpdatedAt));
}
