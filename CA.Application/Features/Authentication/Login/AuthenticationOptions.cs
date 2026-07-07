namespace CA.Application.Features.Authentication.Login;

/// <summary>
/// Business-level authentication settings consumed by Application handlers.
/// </summary>
public sealed class AuthenticationOptions
{
    public const string SectionName = "Authentication";

    public int MaxFailedLoginAttempts { get; init; } = 5;

    public int LockoutMinutes { get; init; } = 15;

    public int RefreshTokenDaysToLive { get; init; } = 30;

    public string FakePasswordHash { get; init; } = "$2a$12$rRaZR.UfMVGVGlLR0r0aC.iN9fv30MWbM6LkjsleM/sCacWrsFdLS";
}
