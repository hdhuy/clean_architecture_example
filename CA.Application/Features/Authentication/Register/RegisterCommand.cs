using CA.Domain.Common;
using CA.Application.Abstractions.Messaging;

namespace CA.Application.Features.Authentication.Register;

public sealed record RegisterCommand(string Email, string DisplayName, string Password)
    : ICommand<Result<RegisterResponse>>;
