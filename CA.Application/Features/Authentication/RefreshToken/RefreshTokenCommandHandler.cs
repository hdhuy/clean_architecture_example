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

    private readonly IAccountRepository _accounts;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IJwtService _jwtService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuthenticationOptions _options;
    private readonly ILogger<RefreshTokenCommandHandler> _logger;

    public RefreshTokenCommandHandler(
        IAccountRepository accounts,
        IRefreshTokenService refreshTokenService,
        IJwtService jwtService,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IOptions<AuthenticationOptions> options,
        ILogger<RefreshTokenCommandHandler> logger)
    {
        _accounts = accounts;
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
        var account = await _accounts.GetByRefreshTokenHashAsync(incomingHash, cancellationToken).ConfigureAwait(false);
        var existingToken = account?.RefreshTokens.FirstOrDefault(token => token.TokenHash == incomingHash);

        if (account is null || existingToken is null || account.IsDeleted)
        {
            _logger.LogWarning("Refresh token rejected from {IpAddress}", request.IpAddress);
            return Result<RefreshTokenResponse>.Failure(InvalidRefreshToken);
        }

        if (existingToken.RevokedAtUtc is not null)
        {
            RevokeActiveRefreshTokens(account, request.IpAddress);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogCritical("Refresh token reuse detected for account {AccountId} from {IpAddress}", account.Id.Value, request.IpAddress);
            return Result<RefreshTokenResponse>.Failure(InvalidRefreshToken);
        }

        if (!existingToken.IsActive(_dateTimeProvider.UtcNow) || !account.CanAuthenticate(_dateTimeProvider.UtcNow))
        {
            _logger.LogWarning("Inactive refresh token rejected for account {AccountId} from {IpAddress}", account.Id.Value, request.IpAddress);
            return Result<RefreshTokenResponse>.Failure(InvalidRefreshToken);
        }

        var rawRefreshToken = _refreshTokenService.GenerateToken();
        var newRefreshTokenHash = _refreshTokenService.HashToken(rawRefreshToken);
        var newRefreshToken = CA.Domain.Entities.RefreshToken.Create(
            account.Id,
            newRefreshTokenHash,
            _dateTimeProvider.UtcNow.AddDays(_options.RefreshTokenDaysToLive));

        existingToken.Revoke(RefreshTokenRevocationReason.Rotated, _dateTimeProvider.UtcNow);

        account.AddRefreshToken(newRefreshToken);

        var authorizationData = await _accounts.GetAuthorizationDataAsync(account.Id, cancellationToken).ConfigureAwait(false);
        var jwt = _jwtService.GenerateAccessToken(account, authorizationData);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result<RefreshTokenResponse>.Success(new RefreshTokenResponse(
            jwt.AccessToken,
            jwt.AccessTokenExpiresAtUtc,
            rawRefreshToken,
            newRefreshToken.ExpiresAtUtc,
            "Bearer"));
    }

    private void RevokeActiveRefreshTokens(Account account, string? ipAddress)
    {
        foreach (var token in account.RefreshTokens.Where(token => token.IsActive(_dateTimeProvider.UtcNow)))
        {
            token.Revoke(RefreshTokenRevocationReason.Reused, _dateTimeProvider.UtcNow);
        }
    }
}
