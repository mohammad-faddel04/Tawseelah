using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class SupportTicketConfiguration : IEntityTypeConfiguration<SupportTicket>
{
    public void Configure(EntityTypeBuilder<SupportTicket> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .ValueGeneratedNever();

        builder.Property(t => t.IssueText)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(t => t.AdminResponse)
            .HasMaxLength(2000);

        builder.HasIndex(t => t.RideId);
        builder.HasIndex(t => t.Status);

        builder.HasOne<Ride>()
            .WithMany()
            .HasForeignKey(t => t.RideId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}