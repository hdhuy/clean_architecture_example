namespace CA.Application.Features.Authentication.Register;

public sealed class EmailVerificationOptions
{
    public const string SectionName = "EmailVerification";

    public int RandomBytes { get; init; } = 32;

    public int TokenHoursToLive { get; init; } = 24;
}
