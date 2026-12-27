using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Data.Configurations
{
    public sealed class FinancialAccountConfiguration : IEntityTypeConfiguration<FinancialAccount>
    {
        public void Configure(EntityTypeBuilder<FinancialAccount> builder)
        {
            builder.HasKey(account => account.Id);

            builder.Property(account => account.Type)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(account => account.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(account => account.CurrencyCode)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(account => account.InitialBalance)
                .HasPrecision(18, 2);
            
            builder.Property(account => account.IsActive)
                .IsRequired();

            builder.Property(account => account.CreatedAt)
                .IsRequired();

            builder.HasIndex(account => account.UserId);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(account => account.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}