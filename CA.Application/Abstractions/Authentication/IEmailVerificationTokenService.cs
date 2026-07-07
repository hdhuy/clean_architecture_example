namespace CA.Application.Abstractions.Authentication;

public interface IEmailVerificationTokenService
{
    string GenerateToken();

    string HashToken(string token);
}
