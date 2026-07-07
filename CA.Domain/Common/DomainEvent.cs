namespace CA.Domain.Common;

/// <summary>
/// Base type for domain events raised by aggregates.
/// </summary>
public abstract record DomainEvent
{
    protected DomainEvent(DateTime occurredOnUtc)
    {
        OccurredOnUtc = occurredOnUtc;
    }

    public DateTime OccurredOnUtc { get; }
}
