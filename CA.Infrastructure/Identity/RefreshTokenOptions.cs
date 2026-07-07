namespace CA.Infrastructure.Identity;

/// <summary>
/// Infrastructure-level settings for refresh token material generation.
/// </summary>
public sealed class RefreshTokenOptions
{
    public const string SectionName = "RefreshTokens";

    public int RandomBytes { get; init; } = 64;
}
