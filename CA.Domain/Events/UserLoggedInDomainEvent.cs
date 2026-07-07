using CA.Domain.Common;
using CA.Domain.ValueObjects;

namespace CA.Domain.Events;

/// <summary>
/// Raised after a user successfully completes credential authentication.
/// </summary>
public sealed record UserLoggedInDomainEvent(UserId UserId, string Email, string? IpAddress, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);
