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

    private EmailVerificationToken(Guid id, AccountId accountId, string tokenHash, DateTime expiresAtUtc)
        : base(id)
    {
        AccountId = accountId;
        TokenHash = tokenHash;
        ExpiresAtUtc = expiresAtUtc;
    }

    public AccountId AccountId { get; private set; }

    public string TokenHash { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? VerifiedAtUtc { get; private set; }

    public Account? Account { get; private set; }

    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAtUtc;

    public bool IsVerified => VerifiedAtUtc is not null;

    public static EmailVerificationToken Create(AccountId accountId, string tokenHash, DateTime expiresAtUtc)
        => new(Guid.CreateVersion7(), accountId, tokenHash, expiresAtUtc);

    public void MarkVerified(DateTime verifiedAtUtc)
    {
        if (VerifiedAtUtc is not null)
        {
            return;
        }

        VerifiedAtUtc = verifiedAtUtc;
    }
}
