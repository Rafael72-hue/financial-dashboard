using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Data.Configurations
{
    public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(category => category.Id);

            builder.Property(category => category.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(category => category.Type)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(category => category.Color)
                .HasMaxLength(20);

            builder.Property(category => category.Icon)
                .HasMaxLength(100);
            
            builder.Property(category => category.IsActive)
                .IsRequired();

            builder.HasIndex(category => category.UserId);
                
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(category => category.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}