using CA.Domain.Common;
using CA.Domain.ValueObjects;

namespace CA.Domain.Events;

/// <summary>
/// Raised after an account successfully completes credential authentication.
/// </summary>
public sealed record AccountLoggedInDomainEvent(AccountId AccountId, string Email, string? IpAddress, DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);
