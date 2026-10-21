using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Cqrs.Core.Infrastructure.Domain.Middlewares;
using BackendMonorepo.Cqrs.Core.Infrastructure.Logger;
using BackendMonorepo.Cqrs.EventSourcing.Domain;
using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;

namespace BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Middlewares;

public class ProcessManagerPublishingMiddleware(IEventBus processManagerBus, DomainEventRecorder recorder, ILogger logger) : ICommandBusMiddleware
{
    public async Task Execute(Command command, Func<Task> nextMiddleware)
    {
        await nextMiddleware();

        List<DomainEvent> events = recorder.RecordedEvents();

        if (events.Count == 0)
        {
            return;
        }

        try
        {
            await processManagerBus.Publish(events);
        }
        catch (Exception ex)
        {
            logger.ErrorLog("[ProcessManager] Error procesando eventos: {0}", ex.Message);
        }

        recorder.Clear();
    }
}
