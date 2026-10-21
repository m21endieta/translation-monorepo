namespace BackendMonorepo.Cqrs.EventSourcing.Domain.Model;


public abstract class DomainEvent()
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;


    public abstract string EventName { get; }
}
