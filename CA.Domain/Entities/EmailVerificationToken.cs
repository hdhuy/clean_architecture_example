using CA.Domain.Common;
using CA.Domain.ValueObjects;

namespace CA.Domain.Entities;

public sealed class EmailVerificationToken : Entity<Guid>
{
    private EmailVerificationToken()
        : base(Guid.Empty)
    {
        TokenHash = string.Empty;
    }

    private EmailVerificationToken(Guid id, UserId userId, string tokenHash, DateTime expiresAtUtc)
        : base(id)
    {
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAtUtc = expiresAtUtc;
    }

    public UserId UserId { get; private set; }

    public string TokenHash { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? VerifiedAtUtc { get; private set; }

    public User? User { get; private set; }

    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAtUtc;

    public bool IsVerified => VerifiedAtUtc is not null;

    public static EmailVerificationToken Create(UserId userId, string tokenHash, DateTime expiresAtUtc)
        => new(Guid.CreateVersion7(), userId, tokenHash, expiresAtUtc);

    public void MarkVerified(DateTime verifiedAtUtc)
    {
        if (VerifiedAtUtc is not null)
        {
            return;
        }

        VerifiedAtUtc = verifiedAtUtc;
    }
}
