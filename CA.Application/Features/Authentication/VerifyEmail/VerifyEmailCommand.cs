using CA.Domain.Common;
using CA.Application.Abstractions.Messaging;

namespace CA.Application.Features.Authentication.VerifyEmail;

public sealed record VerifyEmailCommand(string Token)
    : ICommand<Result<VerifyEmailResponse>>;
