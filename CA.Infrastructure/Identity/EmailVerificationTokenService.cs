using System.Security.Cryptography;
using CA.Application.Abstractions.Authentication;
using CA.Application.Features.Authentication.Register;
using Microsoft.Extensions.Options;

namespace CA.Infrastructure.Identity;

public sealed class EmailVerificationTokenService : IEmailVerificationTokenService
{
    private readonly EmailVerificationOptions _options;

    public EmailVerificationTokenService(IOptions<EmailVerificationOptions> options)
    {
        _options = options.Value;
    }

    public string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(Math.Max(_options.RandomBytes, 32));
        return Base64UrlEncode(bytes);
    }

    public string HashToken(string token)
    {
        var bytes = SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }

    private static string Base64UrlEncode(byte[] bytes)
        => Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}
