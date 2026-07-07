using CA.Domain.Common;
using MediatR;

namespace CA.Application.Features.Authentication.Login;

public sealed record LoginCommand(string Email, string Password, string? IpAddress, string? UserAgent)
    : IRequest<Result<LoginResponse>>;
