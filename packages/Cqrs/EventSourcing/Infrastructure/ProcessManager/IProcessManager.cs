using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;

namespace BackendMonorepo.Cqrs.EventSourcing.Infrastructure.ProcessManager;

public interface IProcessManager<TDomainEvent> where TDomainEvent : DomainEvent
{
    Task Process(TDomainEvent domainEvent);
}
