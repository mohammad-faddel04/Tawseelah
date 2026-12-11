using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class RideRatingConfiguration : IEntityTypeConfiguration<RideRating>
{
    public void Configure(EntityTypeBuilder<RideRating> builder)
    {
        builder.HasKey(rating => rating.Id);
        builder.Property(rating => rating.Id)
            .ValueGeneratedNever();

        builder.HasIndex(rating => new { rating.RideId, rating.RaterId })
            .IsUnique();

        builder.HasOne<Ride>()
            .WithMany(ride => ride.Ratings)
            .HasForeignKey(rating => rating.RideId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
