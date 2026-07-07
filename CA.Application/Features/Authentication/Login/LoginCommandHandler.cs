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

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuthenticationOptions _options;
    private readonly ILogger<LoginCommandHandler> _logger;

    public LoginCommandHandler(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        IRefreshTokenService refreshTokenService,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IOptions<AuthenticationOptions> options,
        ILogger<LoginCommandHandler> logger)
    {
        _users = users;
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
        var user = await _users.GetByEmailAsync(email, cancellationToken).ConfigureAwait(false);

        if (user is null || user.IsDeleted)
        {
            // A fake BCrypt verification keeps unknown-account responses closer to real-account timing.
            _passwordHasher.VerifyPassword(request.Password, _options.FakePasswordHash);
            _logger.LogWarning("Login failed for an unknown or deleted account from {IpAddress}", request.IpAddress);
            return Result<LoginResponse>.Failure(InvalidCredentials);
        }

        if (!user.CanAuthenticate(_dateTimeProvider.UtcNow))
        {
            _logger.LogWarning("Login blocked for user {UserId} from {IpAddress}", user.Id.Value, request.IpAddress);
            return Result<LoginResponse>.Failure(InvalidCredentials);
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            user.RegisterFailedLogin(
                _dateTimeProvider.UtcNow,
                _options.MaxFailedLoginAttempts,
                TimeSpan.FromMinutes(_options.LockoutMinutes));

            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogWarning("Login failed for user {UserId} from {IpAddress}", user.Id.Value, request.IpAddress);
            return Result<LoginResponse>.Failure(InvalidCredentials);
        }

        var jwt = _jwtService.GenerateAccessToken(user);
        var refreshToken = CreateRefreshToken(user, request.IpAddress);

        user.RecordSuccessfulLogin(_dateTimeProvider.UtcNow, request.IpAddress);
        user.AddRefreshToken(refreshToken.Entity);

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Login succeeded for user {UserId} from {IpAddress}", user.Id.Value, request.IpAddress);

        return Result<LoginResponse>.Success(new LoginResponse(
            jwt.AccessToken,
            jwt.AccessTokenExpiresAtUtc,
            refreshToken.RawToken,
            refreshToken.Entity.ExpiresAtUtc,
            "Bearer"));
    }

    private (CA.Domain.Entities.RefreshToken Entity, string RawToken) CreateRefreshToken(User user, string? ipAddress)
    {
        var rawToken = _refreshTokenService.GenerateToken();
        var tokenHash = _refreshTokenService.HashToken(rawToken);
        var entity = CA.Domain.Entities.RefreshToken.Create(
            user.Id,
            tokenHash,
            _dateTimeProvider.UtcNow.AddDays(_options.RefreshTokenDaysToLive));

        return (entity, rawToken);
    }
}
