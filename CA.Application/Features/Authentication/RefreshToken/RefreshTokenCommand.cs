using CA.Domain.Common;
using MediatR;

namespace CA.Application.Features.Authentication.RefreshToken;

public sealed record RefreshTokenCommand(string RefreshToken, string? IpAddress, string? UserAgent)
    : IRequest<Result<RefreshTokenResponse>>;
