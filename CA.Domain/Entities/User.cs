using CA.Domain.Common;
using CA.Domain.Enums;
using CA.Domain.Events;
using CA.Domain.Interfaces;
using CA.Domain.ValueObjects;

namespace CA.Domain.Entities;

public sealed class User : AuditableEntity<UserId>, IAggregateRoot
{
    private readonly List<UserRole> _userRoles = [];
    private readonly List<RefreshToken> _refreshTokens = [];

    private User()
        : base(new UserId(Guid.Empty))
    {
        Email = Email.Create("placeholder@example.com");
        DisplayName = string.Empty;
        PasswordHash = string.Empty;
    }

    private User(UserId id, Email email, string displayName, string passwordHash, bool emailVerified)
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

    public bool IsDeleted { get; private set; }

    public string PasswordHash { get; private set; }

    public AccountStatus Status { get; private set; }

    public bool EmailVerified { get; private set; }

    public int AccessFailedCount { get; private set; }

    public DateTime? LockedUntilUtc { get; private set; }

    public DateTime? LastLoginAtUtc { get; private set; }

    public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    public static User Create(Email email, string displayName, string passwordHash, bool emailVerified = false)
        => new(UserId.New(), email, displayName, passwordHash, emailVerified);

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
        RaiseDomainEvent(new UserLoggedInDomainEvent(Id, Email.Value, ipAddress, utcNow));
    }

    public void VerifyEmail()
    {
        EmailVerified = true;
        Status = AccountStatus.Active;
    }

    public void AddRefreshToken(RefreshToken refreshToken) => _refreshTokens.Add(refreshToken);

    public IEnumerable<string> GetRoleNames()
        => UserRoles
            .Select(userRole => userRole.Role?.Name)
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Select(role => role!);

    public IEnumerable<string> GetPermissionCodes()
        => UserRoles
            .Select(userRole => userRole.Role)
            .Where(role => role is not null)
            .SelectMany(role => role!.PermissionCodes)
            .Distinct(StringComparer.OrdinalIgnoreCase);
}
