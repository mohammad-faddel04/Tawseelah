using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
{
    public void Configure(EntityTypeBuilder<PaymentMethod> builder)
    {
        builder.HasKey(paymentMethod => paymentMethod.Id);
        builder.Property(paymentMethod => paymentMethod.Id)
            .ValueGeneratedNever();
        builder.Ignore(paymentMethod => paymentMethod.DomainEvents);

        builder.Property(paymentMethod => paymentMethod.Token)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(paymentMethod => paymentMethod.Last4Digits)
            .HasMaxLength(4)
            .IsFixedLength()
            .IsRequired();

        builder.HasOne<Rider>()
            .WithMany(rider => rider.PaymentMethods)
            .HasForeignKey("RiderId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex("RiderId", nameof(PaymentMethod.Token))
            .IsUnique();
    }
}
