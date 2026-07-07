using CA.Domain.Common;
using MediatR;

namespace CA.Application.Features.Authentication.Register;

public sealed record RegisterCommand(string Email, string DisplayName, string Password)
    : IRequest<Result<RegisterResponse>>;
