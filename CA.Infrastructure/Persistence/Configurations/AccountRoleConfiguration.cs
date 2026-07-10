using CA.Domain.Entities;
using CA.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CA.Infrastructure.Persistence.Configurations;

public sealed class AccountRoleConfiguration : IEntityTypeConfiguration<AccountRole>
{
    public void Configure(EntityTypeBuilder<AccountRole> builder)
    {
        builder.ToTable("account_roles");
        builder.HasKey(accountRole => new { accountRole.AccountId, accountRole.RoleId });

        builder.Property(accountRole => accountRole.AccountId)
            .HasConversion(accountId => accountId.Value, value => new AccountId(value))
            .IsRequired();

        builder.HasOne(accountRole => accountRole.Account)
            .WithMany(account => account.AccountRoles)
            .HasForeignKey(accountRole => accountRole.AccountId);

        builder.HasOne(accountRole => accountRole.Role)
            .WithMany(role => role.AccountRoles)
            .HasForeignKey(accountRole => accountRole.RoleId);

        builder.HasQueryFilter(accountRole => !accountRole.Account!.IsDeleted);
    }
}
