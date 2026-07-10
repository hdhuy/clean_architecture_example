using CA.Domain.Entities;
using CA.Domain.Enums;
using CA.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CA.Infrastructure.Persistence.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");
        builder.HasKey(account => account.Id);

        builder.Property(account => account.Id)
            .HasConversion(accountId => accountId.Value, value => new AccountId(value))
            .ValueGeneratedNever();

        builder.OwnsOne(account => account.Email, email =>
        {
            email.Property(value => value.Value)
                .HasColumnName("email")
                .HasMaxLength(320)
                .IsRequired();

            email.Property(value => value.NormalizedValue)
                .HasColumnName("normalized_email")
                .HasMaxLength(320)
                .IsRequired();

            email.HasIndex(e => e.NormalizedValue).IsUnique();
        });

        builder.Property(account => account.DisplayName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(account => account.AvatarUrl)
            .HasMaxLength(512);

        builder.Property(account => account.PasswordHash)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(account => account.Status)
            .HasConversion<short>()
            .HasColumnType("smallint")
            .HasDefaultValue(AccountStatus.PendingVerification);

        builder.Property(account => account.AccessFailedCount)
            .HasColumnType("smallint")
            .HasDefaultValue((short)0);

        builder.Property(account => account.IsDeleted).HasDefaultValue(false);

        builder.HasQueryFilter(account => !account.IsDeleted);

        builder.Metadata.FindNavigation(nameof(Account.AccountRoles))?.SetPropertyAccessMode(PropertyAccessMode.Field);
        builder.Metadata.FindNavigation(nameof(Account.RefreshTokens))?.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
