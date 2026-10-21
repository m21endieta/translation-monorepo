namespace BackendMonorepo.Cqrs.EventSourcing.Domain.Model;

public class AggregateRoot(Guid aggregateId) : IAggregateRoot
{
    public Guid AggregateId { get; protected set; } = aggregateId;
    private readonly List<DomainEvent> _domainEvents = [];

    public void Record(DomainEvent @event) => _domainEvents.Add(@event);

    public IReadOnlyCollection<DomainEvent> PullDomainEvents()
    {
        var events = _domainEvents.ToList();
        _domainEvents.Clear();
        return events;
    }
}


