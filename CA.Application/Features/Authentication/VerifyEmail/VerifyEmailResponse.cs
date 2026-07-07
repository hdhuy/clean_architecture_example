namespace CA.Application.Features.Authentication.VerifyEmail;

public sealed record VerifyEmailResponse(Guid UserId, string Email, string DisplayName, string Status);
