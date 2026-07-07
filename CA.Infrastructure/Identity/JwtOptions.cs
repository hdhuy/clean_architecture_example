namespace CA.Infrastructure.Identity;

/// <summary>
/// Strongly typed settings for JWT access token generation and validation.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "CleanArchitectureExample";

    public string Audience { get; init; } = "CleanArchitectureExample.Api";

    public string Secret { get; init; } = "CHANGE_ME_TO_A_LONG_RANDOM_SECRET_AT_LEAST_32_BYTES";

    public int AccessTokenMinutesToLive { get; init; } = 15;
}
