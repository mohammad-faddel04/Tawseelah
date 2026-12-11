using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
            .ValueGeneratedNever();

        builder.Property(s => s.DiscountPercentage)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.HasIndex(s => s.RiderId);

        builder.HasOne<Rider>()
            .WithMany()
            .HasForeignKey(s => s.RiderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}