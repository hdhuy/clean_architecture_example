using CA.Domain.Common;

namespace CA.Domain.Entities;

public sealed class Role : AuditableEntity<Guid>
{
    private readonly List<string> _permissionCodes = [];
    private readonly List<AccountRole> _accountRoles = [];

    private Role()
        : base(Guid.Empty)
    {
        Name = string.Empty;
        NormalizedName = string.Empty;
    }

    public Role(Guid id, string name, IEnumerable<string>? permissionCodes = null)
        : base(id)
    {
        Name = name;
        NormalizedName = name.ToUpperInvariant();

        if (permissionCodes is not null)
        {
            _permissionCodes.AddRange(permissionCodes);
        }
    }

    public string Name { get; private set; }

    public string NormalizedName { get; private set; }

    public IReadOnlyCollection<string> PermissionCodes => _permissionCodes.AsReadOnly();

    public IReadOnlyCollection<AccountRole> AccountRoles => _accountRoles.AsReadOnly();
}
