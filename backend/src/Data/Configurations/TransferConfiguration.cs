using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Data.Configurations;

public sealed class TransferConfiguration : IEntityTypeConfiguration<Transfer>
{
    public void Configure(EntityTypeBuilder<Transfer> builder)
    {
        builder.HasKey(transfer => transfer.Id);

        builder.Property(transfer => transfer.Description)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(transfer => transfer.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(transfer => transfer.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(transfer => transfer.UserId);

        builder.HasOne<FinancialAccount>()
            .WithMany()
            .HasForeignKey(transfer => transfer.SourceAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FinancialAccount>()
            .WithMany()
            .HasForeignKey(transfer => transfer.DestinationAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(transferTable =>
            {
                transferTable.HasCheckConstraint(
                    "CK_Transfers_Different_Accounts",
                    "\"SourceAccountId\" <> \"DestinationAccountId\"");
                transferTable.HasCheckConstraint(
                    "CK_Transfers_Amount_Positive",
                    "\"Amount\" > 0");
            });
    }
}
