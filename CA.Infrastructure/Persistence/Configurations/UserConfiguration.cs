using CA.Domain.Entities;
using CA.Domain.Enums;
using CA.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CA.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id)
            .HasConversion(userId => userId.Value, value => new UserId(value))
            .ValueGeneratedNever();

        builder.OwnsOne(user => user.Email, email =>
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

        builder.Property(user => user.DisplayName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(user => user.PasswordHash)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(user => user.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(AccountStatus.PendingVerification);

        builder.Property(user => user.AccessFailedCount).HasDefaultValue(0);

        builder.Property(user => user.IsDeleted).HasDefaultValue(false);

        builder.HasQueryFilter(user => !user.IsDeleted);

        builder.Metadata.FindNavigation(nameof(User.UserRoles))?.SetPropertyAccessMode(PropertyAccessMode.Field);
        builder.Metadata.FindNavigation(nameof(User.RefreshTokens))?.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
