using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(payment => payment.Id);
        builder.Property(payment => payment.Id)
            .ValueGeneratedNever();
        builder.Ignore(payment => payment.DomainEvents);

        builder.Property(payment => payment.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(payment => payment.IdempotencyKey)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(payment => payment.IdempotencyKey)
            .IsUnique();

        builder.HasIndex(payment => payment.RideId)
            .IsUnique();

        builder.OwnsOne(payment => payment.Amount, moneyBuilder =>
        {
            moneyBuilder.Property(money => money.Amount)
                .HasPrecision(18, 3);

            moneyBuilder.Ignore(money => money.CurrencyCode);
        });

        builder.Navigation(payment => payment.Amount)
            .IsRequired();

        builder.HasOne<Ride>()
            .WithMany()
            .HasForeignKey(payment => payment.RideId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Rider>()
            .WithMany()
            .HasForeignKey(payment => payment.RiderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
