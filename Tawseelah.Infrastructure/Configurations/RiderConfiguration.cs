using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class RiderConfiguration : IEntityTypeConfiguration<Rider>
{
    public void Configure(EntityTypeBuilder<Rider> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Ignore(r => r.DomainEvents);
        builder.Ignore(r => r.AverageRating);

        builder.Property(r => r.Version)
            .IsConcurrencyToken();

        builder.Property(r => r.FirstName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.LastName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.Email)
            .HasMaxLength(150)
            .IsRequired()
            .HasConversion(email => email.ToLowerInvariant(), email => email);

        builder.HasIndex(r => r.Email)
            .IsUnique();

        builder.Property(r => r.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.OwnsOne(r => r.WalletBalance, moneyBuilder =>
        {
            moneyBuilder.Property(m => m.Amount)
                .HasPrecision(18, 3);

            moneyBuilder.Ignore(m => m.CurrencyCode);
        });

    }
}
