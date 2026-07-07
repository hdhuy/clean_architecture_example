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

namespace CA.Application.Features.Authentication.Register;

public sealed class RegisterCommandHandler : ICommandHandler<RegisterCommand, Result<RegisterResponse>>
{
    private static readonly Error EmailAlreadyRegistered = Error.Conflict(
        "Authentication.EmailAlreadyRegistered",
        "The email address is already registered.");

    private readonly IUserRepository _users;
    private readonly IEmailVerificationTokenRepository _emailVerificationTokens;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailVerificationTokenService _emailVerificationTokenService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly EmailVerificationOptions _emailVerificationOptions;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(
        IUserRepository users,
        IEmailVerificationTokenRepository emailVerificationTokens,
        IPasswordHasher passwordHasher,
        IEmailVerificationTokenService emailVerificationTokenService,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IOptions<EmailVerificationOptions> emailVerificationOptions,
        ILogger<RegisterCommandHandler> logger)
    {
        _users = users;
        _emailVerificationTokens = emailVerificationTokens;
        _passwordHasher = passwordHasher;
        _emailVerificationTokenService = emailVerificationTokenService;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _emailVerificationOptions = emailVerificationOptions.Value;
        _logger = logger;
    }

    public async Task<Result<RegisterResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = Email.Create(request.Email);
        var existingUser = await _users.GetByEmailAsync(email, cancellationToken).ConfigureAwait(false);

        if (existingUser is not null)
        {
            _logger.LogWarning("Registration failed because email {Email} is already registered", email.Value);
            return Result<RegisterResponse>.Failure(EmailAlreadyRegistered);
        }

        var passwordHash = _passwordHasher.HashPassword(request.Password);
        var user = User.Create(email, request.DisplayName.Trim(), passwordHash);
        var rawEmailVerificationToken = _emailVerificationTokenService.GenerateToken();
        var emailVerificationToken = EmailVerificationToken.Create(
            user.Id,
            _emailVerificationTokenService.HashToken(rawEmailVerificationToken),
            _dateTimeProvider.UtcNow.AddHours(_emailVerificationOptions.TokenHoursToLive));

        _users.Add(user);
        _emailVerificationTokens.Add(emailVerificationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Registration succeeded for user {UserId}", user.Id.Value);

        return Result<RegisterResponse>.Success(new RegisterResponse(
            user.Id.Value,
            user.Email.Value,
            user.DisplayName,
            rawEmailVerificationToken,
            emailVerificationToken.ExpiresAtUtc));
    }
}
