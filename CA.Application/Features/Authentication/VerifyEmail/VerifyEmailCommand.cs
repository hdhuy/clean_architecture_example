using CA.Domain.Common;
using MediatR;

namespace CA.Application.Features.Authentication.VerifyEmail;

public sealed record VerifyEmailCommand(string Token)
    : IRequest<Result<VerifyEmailResponse>>;
