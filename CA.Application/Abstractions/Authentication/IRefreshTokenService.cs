namespace CA.Application.Abstractions.Authentication;

public interface IRefreshTokenService
{
    string GenerateToken();

    string HashToken(string token);
}
