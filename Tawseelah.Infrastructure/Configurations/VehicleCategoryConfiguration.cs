using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class VehicleCategoryConfiguration : IEntityTypeConfiguration<VehicleCategory>
{
    public void Configure(EntityTypeBuilder<VehicleCategory> builder)
    {
        builder.HasKey(vc => vc.Id);
        builder.Property(vc => vc.Id)
            .ValueGeneratedNever();

        builder.Property(vc => vc.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(vc => vc.Name)
            .IsUnique();

        builder.OwnsOne(vc => vc.BaseFare, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("BaseFareAmount")
                .HasPrecision(18, 3)
                .IsRequired();

            money.Ignore(m => m.CurrencyCode);
        });

        builder.OwnsOne(vc => vc.PricePerKm, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("PricePerKmAmount")
                .HasPrecision(18, 3)
                .IsRequired();

            money.Ignore(m => m.CurrencyCode);
        });

        builder.OwnsOne(vc => vc.PricePerMinute, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("PricePerMinuteAmount")
                .HasPrecision(18, 3)
                .IsRequired();

            money.Ignore(m => m.CurrencyCode);
        });
    }
}