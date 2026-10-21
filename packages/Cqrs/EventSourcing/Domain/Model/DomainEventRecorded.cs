namespace BackendMonorepo.Cqrs.EventSourcing.Domain.Model;

public class DomainEventRecorder
{
    private List<DomainEvent> _events = [];
    public void Record(IEnumerable<DomainEvent> events) =>
        _events = [.. _events, .. events];

    public List<DomainEvent> RecordedEvents() => [.. _events];

    public void Clear() => _events.Clear();
}
