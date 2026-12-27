using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Data.Configurations;

public sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.Description)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(transaction => transaction.Amount)
            .HasPrecision(18, 2);

        builder.Property(transaction => transaction.Type)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(transaction => transaction.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(transaction => transaction.CategoryId)
            .IsRequired();

        builder.Property(transaction => transaction.AccountId)
            .IsRequired();

        builder.Property(transaction => transaction.Notes)
            .HasColumnType("text[]");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(transaction => transaction.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(transaction => transaction.UserId);
        builder.HasIndex(transaction => transaction.OccurredAt);

        builder.HasOne<FinancialAccount>()
            .WithMany()
            .HasForeignKey(transaction => transaction.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(transaction => transaction.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(transactionTable => transactionTable
            .HasCheckConstraint(
                "CK_Transactions_Amount_Positive",
                "\"Amount\" > 0"));
    }
}
