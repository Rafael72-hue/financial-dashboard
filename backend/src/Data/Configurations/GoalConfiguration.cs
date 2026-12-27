
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Data.Configurations
{
    public sealed class GoalConfiguration: IEntityTypeConfiguration<Goal>
    {
        public void Configure(EntityTypeBuilder<Goal> builder)
        {
            builder.HasKey(goal => goal.Id);

            builder.Property(goal => goal.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(goal => goal.Description)
                .HasMaxLength(500);

            builder.Property(goal => goal.TargetAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(goal => goal.IsCompleted)
                .IsRequired();

            builder.HasIndex(goal => goal.UserId);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(goal => goal.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(goalTable => goalTable
                .HasCheckConstraint("CK_Goals_TargetAmount_Positive", "\"TargetAmount\" > 0"));
        }
    }
}