using CA.Application.Abstractions.Messaging;
using CA.Domain.Events;
using Microsoft.Extensions.Logging;

namespace CA.Application.Features.Authentication.Events;

public sealed class RefreshTokenRevokedDomainEventHandler : IDomainEventHandler<RefreshTokenRevokedDomainEvent>
{
    private readonly ILogger<RefreshTokenRevokedDomainEventHandler> _logger;

    public RefreshTokenRevokedDomainEventHandler(ILogger<RefreshTokenRevokedDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(RefreshTokenRevokedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Refresh token revoked: {RefreshTokenId} for account {AccountId}, reason {Reason}",
            domainEvent.RefreshTokenId,
            domainEvent.AccountId.Value,
            domainEvent.Reason);

        return Task.CompletedTask;
    }
}
