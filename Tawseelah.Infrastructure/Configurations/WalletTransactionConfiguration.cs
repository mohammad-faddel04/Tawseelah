using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tawseelah.Domain.Entities;

namespace Tawseelah.Infrastructure.Configurations;

internal sealed class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder.HasKey(transaction => transaction.Id);
        builder.Property(transaction => transaction.Id)
            .ValueGeneratedNever();
        builder.Ignore(transaction => transaction.DomainEvents);

        builder.Property(transaction => transaction.Type)
            .HasConversion<string>();

        builder.OwnsOne(transaction => transaction.Amount, moneyBuilder =>
        {
            moneyBuilder.Property(money => money.Amount)
                .HasPrecision(18, 3);
            moneyBuilder.Ignore(money => money.CurrencyCode);
        });

        builder.Navigation(transaction => transaction.Amount)
            .IsRequired();

        builder.HasOne<Rider>()
            .WithMany(rider => rider.WalletTransactions)
            .HasForeignKey(transaction => transaction.RiderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
