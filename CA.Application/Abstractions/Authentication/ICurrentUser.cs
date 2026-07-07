using CA.Domain.ValueObjects;

namespace CA.Application.Abstractions.Authentication;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    UserId? UserId { get; }

    string? Email { get; }

    string? IpAddress { get; }
}
