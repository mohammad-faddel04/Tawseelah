using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;
internal sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.HasKey(d=>d.Id);
        builder.Property(d => d.Id)
            .ValueGeneratedNever();
        builder.Ignore(d => d.DomainEvents);
        builder.Property(d=>d.LicensePlate).HasMaxLength(10);
        builder.HasOne<VehicleCategory>()
            .WithMany()
            .HasForeignKey(d => d.VehicleCategoryId)
            .IsRequired(true)
            .OnDelete(DeleteBehavior.Restrict);
    }
}