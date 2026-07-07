namespace CA.Application.Abstractions.Authentication;

public sealed record TokenPair(string AccessToken, DateTime AccessTokenExpiresAtUtc);
