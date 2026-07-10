namespace CA.Application.Features.Authentication.VerifyEmail;

public sealed record VerifyEmailResponse(Guid AccountId, string Email, string DisplayName, string Status);
