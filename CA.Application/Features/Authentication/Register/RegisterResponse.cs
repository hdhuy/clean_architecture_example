namespace CA.Application.Features.Authentication.Register;

public sealed record RegisterResponse(
    Guid AccountId,
    string Email,
    string DisplayName,
    string EmailVerificationToken,
    DateTime EmailVerificationTokenExpiresAtUtc);
