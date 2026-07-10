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

    private RefreshToken(Guid id, AccountId accountId, string tokenHash, DateTime expiresAtUtc)
        : base(id)
    {
        AccountId = accountId;
        TokenHash = tokenHash;
        ExpiresAtUtc = expiresAtUtc;
    }

    public AccountId AccountId { get; private set; }

    public string TokenHash { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? RevokedAtUtc { get; private set; }

    public RefreshTokenRevocationReason? RevocationReason { get; private set; }

    public Account? Account { get; private set; }

    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAtUtc;

    public bool IsActive(DateTime utcNow) => RevokedAtUtc is null && !IsExpired(utcNow);

    public static RefreshToken Create(AccountId accountId, string tokenHash, DateTime expiresAtUtc)
        => new(Guid.CreateVersion7(), accountId, tokenHash, expiresAtUtc);

    public void Revoke(RefreshTokenRevocationReason reason, DateTime revokedAtUtc)
    {
        if (RevokedAtUtc is not null)
        {
            return;
        }

        RevokedAtUtc = revokedAtUtc;
        RevocationReason = reason;

        RaiseDomainEvent(new RefreshTokenRevokedDomainEvent(AccountId, Id, reason, revokedAtUtc));
    }
}
