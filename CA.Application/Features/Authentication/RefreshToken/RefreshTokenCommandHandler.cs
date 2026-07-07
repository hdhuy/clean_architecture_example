using CA.Application.Abstractions.Authentication;
using CA.Application.Abstractions.Common;
using CA.Application.Abstractions.Messaging;
using CA.Application.Abstractions.Repositories;
using CA.Application.Features.Authentication.Login;
using CA.Domain.Common;
using CA.Domain.Entities;
using CA.Domain.Enums;
using CA.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CA.Application.Features.Authentication.RefreshToken;

public sealed class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, Result<RefreshTokenResponse>>
{
    private static readonly Error InvalidRefreshToken = Error.Unauthorized(
        "Authentication.InvalidRefreshToken",
        "The refresh token is invalid.");

    private readonly IUserRepository _users;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IJwtService _jwtService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuthenticationOptions _options;
    private readonly ILogger<RefreshTokenCommandHandler> _logger;

    public RefreshTokenCommandHandler(
        IUserRepository users,
        IRefreshTokenService refreshTokenService,
        IJwtService jwtService,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IOptions<AuthenticationOptions> options,
        ILogger<RefreshTokenCommandHandler> logger)
    {
        _users = users;
        _refreshTokenService = refreshTokenService;
        _jwtService = jwtService;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<RefreshTokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var incomingHash = _refreshTokenService.HashToken(request.RefreshToken);
        var user = await _users.GetByRefreshTokenHashAsync(incomingHash, cancellationToken).ConfigureAwait(false);
        var existingToken = user?.RefreshTokens.FirstOrDefault(token => token.TokenHash == incomingHash);

        if (user is null || existingToken is null || user.IsDeleted)
        {
            _logger.LogWarning("Refresh token rejected from {IpAddress}", request.IpAddress);
            return Result<RefreshTokenResponse>.Failure(InvalidRefreshToken);
        }

        if (existingToken.RevokedAtUtc is not null)
        {
            RevokeActiveRefreshTokens(user, request.IpAddress);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogCritical("Refresh token reuse detected for user {UserId} from {IpAddress}", user.Id.Value, request.IpAddress);
            return Result<RefreshTokenResponse>.Failure(InvalidRefreshToken);
        }

        if (!existingToken.IsActive(_dateTimeProvider.UtcNow) || !user.CanAuthenticate(_dateTimeProvider.UtcNow))
        {
            _logger.LogWarning("Inactive refresh token rejected for user {UserId} from {IpAddress}", user.Id.Value, request.IpAddress);
            return Result<RefreshTokenResponse>.Failure(InvalidRefreshToken);
        }

        var rawRefreshToken = _refreshTokenService.GenerateToken();
        var newRefreshTokenHash = _refreshTokenService.HashToken(rawRefreshToken);
        var newRefreshToken = CA.Domain.Entities.RefreshToken.Create(
            user.Id,
            newRefreshTokenHash,
            _dateTimeProvider.UtcNow.AddDays(_options.RefreshTokenDaysToLive));

        existingToken.Revoke(RefreshTokenRevocationReason.Rotated, _dateTimeProvider.UtcNow);

        user.AddRefreshToken(newRefreshToken);

        var jwt = _jwtService.GenerateAccessToken(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result<RefreshTokenResponse>.Success(new RefreshTokenResponse(
            jwt.AccessToken,
            jwt.AccessTokenExpiresAtUtc,
            rawRefreshToken,
            newRefreshToken.ExpiresAtUtc,
            "Bearer"));
    }

    private void RevokeActiveRefreshTokens(User user, string? ipAddress)
    {
        foreach (var token in user.RefreshTokens.Where(token => token.IsActive(_dateTimeProvider.UtcNow)))
        {
            token.Revoke(RefreshTokenRevocationReason.Reused, _dateTimeProvider.UtcNow);
        }
    }
}
