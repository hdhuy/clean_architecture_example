using CA.Domain.Common;
using CA.Domain.Enums;
using CA.Domain.Events;
using CA.Domain.Interfaces;
using CA.Domain.ValueObjects;

namespace CA.Domain.Entities;

public sealed class Account : AuditableEntity<AccountId>, IAggregateRoot
{
    private readonly List<AccountRole> _accountRoles = [];
    private readonly List<RefreshToken> _refreshTokens = [];

    private Account()
        : base(new AccountId(Guid.Empty))
    {
        Email = Email.Create("placeholder@example.com");
        DisplayName = string.Empty;
        PasswordHash = string.Empty;
    }

    private Account(AccountId id, Email email, string displayName, string passwordHash, bool emailVerified)
        : base(id)
    {
        Email = email;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        Status = emailVerified ? AccountStatus.Active : AccountStatus.PendingVerification;
        EmailVerified = emailVerified;
    }

    public Email Email { get; private set; }

    public string DisplayName { get; private set; }

    public string? AvatarUrl { get; private set; }

    public bool IsDeleted { get; private set; }

    public string PasswordHash { get; private set; }

    public AccountStatus Status { get; private set; }

    public bool EmailVerified { get; private set; }

    public short AccessFailedCount { get; private set; }

    public DateTime? LockedUntilUtc { get; private set; }

    public DateTime? LastLoginAtUtc { get; private set; }

    public IReadOnlyCollection<AccountRole> AccountRoles => _accountRoles.AsReadOnly();

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    public static Account Create(Email email, string displayName, string passwordHash, bool emailVerified = false)
        => new(AccountId.New(), email, displayName, passwordHash, emailVerified);

    public bool IsLocked(DateTime utcNow) => LockedUntilUtc is not null && LockedUntilUtc > utcNow;

    public bool CanAuthenticate(DateTime utcNow)
        => Status == AccountStatus.Active && EmailVerified && !IsLocked(utcNow);

    public void RegisterFailedLogin(DateTime utcNow, int maxFailedAttempts, TimeSpan lockoutDuration)
    {
        AccessFailedCount++;

        if (AccessFailedCount >= maxFailedAttempts)
        {
            LockedUntilUtc = utcNow.Add(lockoutDuration);
        }
    }

    public void RecordSuccessfulLogin(DateTime utcNow, string? ipAddress)
    {
        AccessFailedCount = 0;
        LockedUntilUtc = null;
        LastLoginAtUtc = utcNow;
        RaiseDomainEvent(new AccountLoggedInDomainEvent(Id, Email.Value, ipAddress, utcNow));
    }

    public void VerifyEmail()
    {
        EmailVerified = true;
        Status = AccountStatus.Active;
    }

    public void AddRefreshToken(RefreshToken refreshToken) => _refreshTokens.Add(refreshToken);

    public IEnumerable<string> GetRoleNames()
        => AccountRoles
            .Select(accountRole => accountRole.Role?.Name)
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Select(role => role!);

    public IEnumerable<string> GetPermissionCodes()
        => AccountRoles
            .Select(accountRole => accountRole.Role)
            .Where(role => role is not null)
            .SelectMany(role => role!.PermissionCodes)
            .Distinct(StringComparer.OrdinalIgnoreCase);
}
