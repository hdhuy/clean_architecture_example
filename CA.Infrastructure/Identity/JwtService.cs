using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CA.Application.Abstractions.Authentication;
using CA.Application.Abstractions.Common;
using CA.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CA.Infrastructure.Identity;

public sealed class JwtService : IJwtService
{
    private readonly JwtOptions _options;
    private readonly IDateTimeProvider _dateTimeProvider;

    public JwtService(IOptions<JwtOptions> options, IDateTimeProvider dateTimeProvider)
    {
        _options = options.Value;
        _dateTimeProvider = dateTimeProvider;
    }

    public TokenPair GenerateAccessToken(Account account, AccountAuthorizationData authorizationData)
    {
        var expiresAtUtc = _dateTimeProvider.UtcNow.AddMinutes(_options.AccessTokenMinutesToLive);
        var signingCredentials = CreateSigningCredentials();
        var claims = CreateClaims(account, authorizationData);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: _dateTimeProvider.UtcNow,
            expires: expiresAtUtc,
            signingCredentials: signingCredentials);

        return new TokenPair(new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }

    private SigningCredentials CreateSigningCredentials()
    {
        if (Encoding.UTF8.GetByteCount(_options.Secret) < 32)
        {
            throw new InvalidOperationException("JWT secret must be at least 32 bytes.");
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
        return new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    }

    private static IEnumerable<Claim> CreateClaims(Account account, AccountAuthorizationData authorizationData)
    {
        yield return new Claim(JwtRegisteredClaimNames.Sub, account.Id.Value.ToString());
        yield return new Claim(JwtRegisteredClaimNames.Email, account.Email.Value);
        yield return new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString());
        yield return new Claim(ClaimTypes.NameIdentifier, account.Id.Value.ToString());
        yield return new Claim(ClaimTypes.Email, account.Email.Value);

        foreach (var role in authorizationData.RoleNames)
        {
            yield return new Claim(ClaimTypes.Role, role);
        }

        foreach (var permission in authorizationData.PermissionCodes)
        {
            yield return new Claim("permission", permission);
        }
    }
}
