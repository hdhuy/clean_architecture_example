using CA.Application.Abstractions.Authentication;
using CA.Application.Abstractions.Common;
using CA.Application.Abstractions.Messaging;
using CA.Application.Abstractions.Repositories;
using CA.Domain.Common;
using CA.Domain.Entities;
using CA.Domain.Interfaces;
using CA.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CA.Application.Features.Authentication.Login;

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, Result<LoginResponse>>
{
    private static readonly Error InvalidCredentials = Error.Unauthorized(
        "Authentication.InvalidCredentials",
        "The email or password is invalid.");

    private readonly IAccountRepository _accounts;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuthenticationOptions _options;
    private readonly ILogger<LoginCommandHandler> _logger;

    public LoginCommandHandler(
        IAccountRepository accounts,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        IRefreshTokenService refreshTokenService,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IOptions<AuthenticationOptions> options,
        ILogger<LoginCommandHandler> logger)
    {
        _accounts = accounts;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _refreshTokenService = refreshTokenService;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = Email.Create(request.Email);
        var account = await _accounts.GetByEmailAsync(email, cancellationToken).ConfigureAwait(false);

        if (account is null || account.IsDeleted)
        {
            // A fake BCrypt verification keeps unknown-account responses closer to real-account timing.
            _passwordHasher.VerifyPassword(request.Password, _options.FakePasswordHash);
            _logger.LogWarning("Login failed for an unknown or deleted account from {IpAddress}", request.IpAddress);
            return Result<LoginResponse>.Failure(InvalidCredentials);
        }

        if (!account.CanAuthenticate(_dateTimeProvider.UtcNow))
        {
            _logger.LogWarning("Login blocked for account {AccountId} from {IpAddress}", account.Id.Value, request.IpAddress);
            return Result<LoginResponse>.Failure(InvalidCredentials);
        }

        if (!_passwordHasher.VerifyPassword(request.Password, account.PasswordHash))
        {
            account.RegisterFailedLogin(
                _dateTimeProvider.UtcNow,
                _options.MaxFailedLoginAttempts,
                TimeSpan.FromMinutes(_options.LockoutMinutes));

            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogWarning("Login failed for account {AccountId} from {IpAddress}", account.Id.Value, request.IpAddress);
            return Result<LoginResponse>.Failure(InvalidCredentials);
        }

        var authorizationData = await _accounts.GetAuthorizationDataAsync(account.Id, cancellationToken).ConfigureAwait(false);
        var jwt = _jwtService.GenerateAccessToken(account, authorizationData);
        var refreshToken = CreateRefreshToken(account, request.IpAddress);

        account.RecordSuccessfulLogin(_dateTimeProvider.UtcNow, request.IpAddress);
        account.AddRefreshToken(refreshToken.Entity);

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Login succeeded for account {AccountId} from {IpAddress}", account.Id.Value, request.IpAddress);

        return Result<LoginResponse>.Success(new LoginResponse(
            jwt.AccessToken,
            jwt.AccessTokenExpiresAtUtc,
            refreshToken.RawToken,
            refreshToken.Entity.ExpiresAtUtc,
            "Bearer"));
    }

    private (CA.Domain.Entities.RefreshToken Entity, string RawToken) CreateRefreshToken(Account account, string? ipAddress)
    {
        var rawToken = _refreshTokenService.GenerateToken();
        var tokenHash = _refreshTokenService.HashToken(rawToken);
        var entity = CA.Domain.Entities.RefreshToken.Create(
            account.Id,
            tokenHash,
            _dateTimeProvider.UtcNow.AddDays(_options.RefreshTokenDaysToLive));

        return (entity, rawToken);
    }
}
