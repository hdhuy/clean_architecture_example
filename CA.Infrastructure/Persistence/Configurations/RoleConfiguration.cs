using CA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CA.Infrastructure.Persistence.Configurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");
        builder.HasKey(role => role.Id);

        builder.Property(role => role.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(role => role.NormalizedName)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(role => role.NormalizedName).IsUnique();

        builder.Property<List<string>>("_permissionCodes")
            .HasColumnName("permission_codes")
            .HasColumnType("jsonb");

        builder.Metadata.FindNavigation(nameof(Role.AccountRoles))?.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
