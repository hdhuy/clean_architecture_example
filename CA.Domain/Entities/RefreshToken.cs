using CA.Domain.Common;
using CA.Domain.Enums;
using CA.Domain.Events;
using CA.Domain.ValueObjects;

namespace CA.Domain.Entities;

public sealed class RefreshToken : Entity<Guid>
{
    private RefreshToken()
        : base(Guid.Empty)
    {
        TokenHash = string.Empty;
    }

    private RefreshToken(Guid id, UserId userId, string tokenHash, DateTime expiresAtUtc)
        : base(id)
    {
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAtUtc = expiresAtUtc;
    }

    public UserId UserId { get; private set; }

    public string TokenHash { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? RevokedAtUtc { get; private set; }

    public RefreshTokenRevocationReason? RevocationReason { get; private set; }

    public User? User { get; private set; }

    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAtUtc;

    public bool IsActive(DateTime utcNow) => RevokedAtUtc is null && !IsExpired(utcNow);

    public static RefreshToken Create(UserId userId, string tokenHash, DateTime expiresAtUtc)
        => new(Guid.CreateVersion7(), userId, tokenHash, expiresAtUtc);

    public void Revoke(RefreshTokenRevocationReason reason, DateTime revokedAtUtc)
    {
        if (RevokedAtUtc is not null)
        {
            return;
        }

        RevokedAtUtc = revokedAtUtc;
        RevocationReason = reason;

        RaiseDomainEvent(new RefreshTokenRevokedDomainEvent(UserId, Id, reason, revokedAtUtc));
    }
}
