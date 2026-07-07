using CA.Application.Abstractions.Authentication;

namespace CA.Infrastructure.Identity;

public sealed class PasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    public string HashPassword(string password)
        => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool VerifyPassword(string password, string passwordHash)
        => BCrypt.Net.BCrypt.Verify(password, passwordHash);

    public bool NeedsRehash(string passwordHash)
        => BCrypt.Net.BCrypt.PasswordNeedsRehash(passwordHash, WorkFactor);
}
