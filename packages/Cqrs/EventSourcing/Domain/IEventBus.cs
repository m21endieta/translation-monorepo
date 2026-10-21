using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;

namespace BackendMonorepo.Cqrs.EventSourcing.Domain;

public interface IEventBus
{
    Task Publish(IEnumerable<DomainEvent> domainEvents);
}
