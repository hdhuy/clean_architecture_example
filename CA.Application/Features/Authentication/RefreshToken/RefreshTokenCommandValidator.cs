using FluentValidation;

namespace CA.Application.Features.Authentication.RefreshToken;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(command => command.RefreshToken)
            .NotEmpty()
            .MinimumLength(64)
            .MaximumLength(512);
    }
}
