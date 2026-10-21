namespace BackendMonorepo.Cqrs.EventSourcing.Domain.Model;

public class InMemoryEventBus(DomainEventRecorder domainEventRecorded) : IEventBus
{
    public Task Publish(IEnumerable<DomainEvent> domainEvents)
    {
        domainEventRecorded.Record(domainEvents);
        return Task.CompletedTask;
    }
}
