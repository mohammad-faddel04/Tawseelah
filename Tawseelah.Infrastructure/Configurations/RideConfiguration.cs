using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class RideConfiguration : IEntityTypeConfiguration<Ride>
{
    public void Configure(EntityTypeBuilder<Ride> builder)
    {   
        builder.HasKey(ride => ride.Id);
        builder.Property(ride => ride.Id)
            .ValueGeneratedNever();
        builder.Ignore(ride => ride.DomainEvents);
        builder.Ignore(ride => ride.IsActive);

        builder.Property(ride => ride.PickupLocation)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(ride => ride.DropoffLocation)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(ride => ride.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(ride => ride.LastCancellationReason)
            .HasConversion<string>();

        builder.Property(ride => ride.Version)
            .IsConcurrencyToken();

        builder.OwnsOne(ride => ride.Fare, moneyBuilder =>
        {
            moneyBuilder.Property(money => money.Amount)
                .HasPrecision(18, 3);
            moneyBuilder.Ignore(money => money.CurrencyCode);
        });

        builder.Navigation(ride => ride.Fare)
            .IsRequired();

        builder.OwnsOne(ride => ride.PickupCoordinates, locationBuilder =>
        {
            locationBuilder.Property(location => location.Latitude)
                .HasColumnName("PickupLatitude");
            locationBuilder.Property(location => location.Longitude)
                .HasColumnName("PickupLongitude");
        });

        builder.Navigation(ride => ride.PickupCoordinates)
            .IsRequired();

        builder.OwnsOne(ride => ride.DropoffCoordinates, locationBuilder =>
        {
            locationBuilder.Property(location => location.Latitude)
                .HasColumnName("DropoffLatitude");
            locationBuilder.Property(location => location.Longitude)
                .HasColumnName("DropoffLongitude");
        });

        builder.Navigation(ride => ride.DropoffCoordinates)
            .IsRequired();

        builder.HasOne<Rider>()
            .WithMany()
            .HasForeignKey(ride => ride.RiderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<VehicleCategory>()
            .WithMany()
            .HasForeignKey(ride => ride.RequestedCategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Driver>()
            .WithMany()
            .HasForeignKey(ride => ride.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Vehicle>()
            .WithMany()
            .HasForeignKey(ride => ride.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ride => new { ride.RiderId, ride.Status });
        builder.HasIndex(ride => new { ride.RequestedCategoryId, ride.Status, ride.CreatedAt });

        builder.Navigation(ride => ride.Ratings)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
