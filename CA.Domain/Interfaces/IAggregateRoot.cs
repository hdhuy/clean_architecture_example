namespace CA.Domain.Interfaces;

/// <summary>
/// A marker interface that identifies an Entity as an Aggregate Root in Domain-Driven Design (DDD).
/// </summary>
/// <remarks>
/// The Aggregate Root acts as the gatekeeper for a cluster of associated objects (Entities and Value Objects),
/// ensuring data integrity and enforcing business rules (invariants) for the entire boundary.
/// All external requests must interact only with this root entity.
/// </remarks>
public interface IAggregateRoot
{
}
