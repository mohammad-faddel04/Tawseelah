using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.HasKey(driver => driver.Id);
        builder.Ignore(driver => driver.DomainEvents);
        builder.Ignore(driver => driver.AverageRating);
        builder.Ignore(driver => driver.AcceptanceRate);
        builder.Ignore(driver => driver.CancellationRate);

        builder.Property(driver => driver.Status)
            .HasConversion<string>();

        builder.Property(driver => driver.FirstName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(driver => driver.LastName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(driver => driver.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(driver => driver.Version)
            .IsConcurrencyToken();

        builder.HasOne<Vehicle>()
            .WithOne()
            .HasForeignKey<Driver>(driver => driver.VehicleId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(driver => driver.EarningsBalance, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Amount)
                .HasPrecision(18, 3);
            moneyBuilder.Ignore(money => money.CurrencyCode);
        });

        builder.OwnsOne(driver => driver.CurrentLocation, locationBuilder =>
        {
            locationBuilder.Property(location => location.Latitude)
                .HasColumnName("CurrentLocationLatitude");
            locationBuilder.Property(location => location.Longitude)
                .HasColumnName("CurrentLocationLongitude");
        });

        builder.Navigation(driver => driver.CurrentLocation)
            .IsRequired(false);
    }
}