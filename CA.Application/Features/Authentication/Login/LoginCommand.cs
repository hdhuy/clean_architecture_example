using CA.Domain.Common;
using CA.Application.Abstractions.Messaging;

namespace CA.Application.Features.Authentication.Login;

public sealed record LoginCommand(string Email, string Password, string? IpAddress, string? UserAgent)
    : ICommand<Result<LoginResponse>>;
