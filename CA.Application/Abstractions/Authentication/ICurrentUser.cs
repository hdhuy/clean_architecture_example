using CA.Domain.ValueObjects;

namespace CA.Application.Abstractions.Authentication;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    AccountId? AccountId { get; }

    string? Email { get; }

    string? IpAddress { get; }
}
