using CA.Application.Abstractions.Messaging;
using CA.Domain.Events;
using Microsoft.Extensions.Logging;

namespace CA.Application.Features.Authentication.Events;

public sealed class AccountLoggedInDomainEventHandler : IDomainEventHandler<AccountLoggedInDomainEvent>
{
    private readonly ILogger<AccountLoggedInDomainEventHandler> _logger;

    public AccountLoggedInDomainEventHandler(ILogger<AccountLoggedInDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(AccountLoggedInDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Account logged in: {AccountId} from {IpAddress}",
            domainEvent.AccountId.Value,
            domainEvent.IpAddress);

        return Task.CompletedTask;
    }
}
