using CA.Domain.ValueObjects;

namespace CA.Domain.Entities;

public sealed class UserRole
{
    private UserRole()
    {
    }

    public UserRole(UserId userId, Guid roleId)
    {
        UserId = userId;
        RoleId = roleId;
    }

    public UserId UserId { get; private set; }

    public Guid RoleId { get; private set; }

    public User? User { get; private set; }

    public Role? Role { get; private set; }
}
