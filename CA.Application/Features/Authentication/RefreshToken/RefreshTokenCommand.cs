using CA.Domain.Common;
using CA.Application.Abstractions.Messaging;

namespace CA.Application.Features.Authentication.RefreshToken;

public sealed record RefreshTokenCommand(string RefreshToken, string? IpAddress, string? UserAgent)
    : ICommand<Result<RefreshTokenResponse>>;
