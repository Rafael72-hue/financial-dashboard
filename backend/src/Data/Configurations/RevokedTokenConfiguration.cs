using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Data.Configurations;

public sealed class RevokedTokenConfiguration : IEntityTypeConfiguration<RevokedToken>
{
    public void Configure(EntityTypeBuilder<RevokedToken> builder)
    {
        builder.HasKey(token => token.Jti);

        builder.Property(token => token.Jti)
            .IsRequired()
            .HasMaxLength(36);

        builder.Property(token => token.ExpiresAt)
            .IsRequired();

        builder.HasIndex(token => token.ExpiresAt);
    }
}
