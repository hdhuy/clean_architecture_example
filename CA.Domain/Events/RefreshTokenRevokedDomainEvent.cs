using CA.Domain.Common;
using CA.Domain.Enums;
using CA.Domain.ValueObjects;

namespace CA.Domain.Events;

/// <summary>
/// Raised whenever a refresh token is revoked for audit and security workflows.
/// </summary>
public sealed record RefreshTokenRevokedDomainEvent(
    AccountId AccountId,
    Guid RefreshTokenId,
    RefreshTokenRevocationReason Reason,
    DateTime OccurredOnUtc)
    : DomainEvent(OccurredOnUtc);
