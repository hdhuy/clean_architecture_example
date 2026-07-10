using CA.Application.Abstractions.Authentication;
using CA.Application.Abstractions.Common;
using CA.Application.Abstractions.Messaging;
using CA.Application.Abstractions.Repositories;
using CA.Domain.Common;
using CA.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace CA.Application.Features.Authentication.VerifyEmail;

public sealed class VerifyEmailCommandHandler : ICommandHandler<VerifyEmailCommand, Result<VerifyEmailResponse>>
{
    private static readonly Error InvalidToken = Error.Validation(
        "Authentication.InvalidEmailVerificationToken",
        "The email verification token is invalid.");

    private static readonly Error ExpiredToken = Error.Validation(
        "Authentication.EmailVerificationTokenExpired",
        "The email verification token has expired.");

    private readonly IEmailVerificationTokenRepository _tokens;
    private readonly IEmailVerificationTokenService _tokenService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<VerifyEmailCommandHandler> _logger;

    public VerifyEmailCommandHandler(
        IEmailVerificationTokenRepository tokens,
        IEmailVerificationTokenService tokenService,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        ILogger<VerifyEmailCommandHandler> logger)
    {
        _tokens = tokens;
        _tokenService = tokenService;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<VerifyEmailResponse>> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _tokenService.HashToken(request.Token);
        var token = await _tokens.GetByTokenHashAsync(tokenHash, cancellationToken).ConfigureAwait(false);

        if (token?.Account is null || token.Account.IsDeleted || token.IsVerified)
        {
            return Result<VerifyEmailResponse>.Failure(InvalidToken);
        }

        if (token.IsExpired(_dateTimeProvider.UtcNow))
        {
            return Result<VerifyEmailResponse>.Failure(ExpiredToken);
        }

        token.MarkVerified(_dateTimeProvider.UtcNow);
        token.Account.VerifyEmail();

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Email verified for account {AccountId}", token.AccountId.Value);

        return Result<VerifyEmailResponse>.Success(new VerifyEmailResponse(
            token.Account.Id.Value,
            token.Account.Email.Value,
            token.Account.DisplayName,
            token.Account.Status.ToString()));
    }
}
