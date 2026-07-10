using CA.Domain.Entities;
using CA.Domain.Enums;
using CA.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CA.Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");
        builder.HasKey(refreshToken => refreshToken.Id);

        builder.Property(refreshToken => refreshToken.Id)
            .ValueGeneratedNever();

        builder.Property(refreshToken => refreshToken.AccountId)
            .HasConversion(accountId => accountId.Value, value => new AccountId(value))
            .IsRequired();

        builder.Property(refreshToken => refreshToken.TokenHash)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(refreshToken => refreshToken.RevocationReason)
            .HasConversion<short>()
            .HasColumnType("smallint");

        builder.HasIndex(refreshToken => refreshToken.TokenHash).IsUnique();
        builder.HasIndex(refreshToken => new { refreshToken.AccountId, refreshToken.ExpiresAtUtc });

        builder.HasOne(refreshToken => refreshToken.Account)
            .WithMany(account => account.RefreshTokens)
            .HasForeignKey(refreshToken => refreshToken.AccountId);

        builder.HasQueryFilter(refreshToken => !refreshToken.Account!.IsDeleted);
    }
}
