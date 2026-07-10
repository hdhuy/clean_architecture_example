using CA.Domain.ValueObjects;

namespace CA.Domain.Entities;

public sealed class AccountRole
{
    private AccountRole()
    {
    }

    public AccountRole(AccountId accountId, Guid roleId)
    {
        AccountId = accountId;
        RoleId = roleId;
    }

    public AccountId AccountId { get; private set; }

    public Guid RoleId { get; private set; }

    public Account? Account { get; private set; }

    public Role? Role { get; private set; }
}
