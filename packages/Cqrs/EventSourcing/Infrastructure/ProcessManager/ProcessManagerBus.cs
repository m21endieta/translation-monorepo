using BackendMonorepo.Cqrs.EventSourcing.Domain;
using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;
using Microsoft.Extensions.DependencyInjection;

namespace BackendMonorepo.Cqrs.EventSourcing.Infrastructure.ProcessManager;

public record ProcessManagerRegistration(Type ProcessManagerType, Type EventType);

public class ProcessManagerBus(Dictionary<Type, List<Type>> processManagers, IServiceProvider provider) : IEventBus
{
    public async Task Publish(IEnumerable<DomainEvent> domainEvents)
    {
        foreach (DomainEvent domainEvent in domainEvents)
        {
            Type type = domainEvent.GetType();
            using IServiceScope scope = provider.CreateScope();

            if (!processManagers.TryGetValue(type, out List<Type>? registeredProcessManagers))
            {
                continue;
            }

            foreach (Type register in registeredProcessManagers)
            {
                dynamic manager = scope.ServiceProvider.GetRequiredService(register);
                await manager.Process(domainEvent);
            }
        }
    }
}
