using System.Text.Json;
using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Cqrs.Core.Infrastructure.Domain.Middlewares;
using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Middlewares;

public record OutboxMessageDto(Guid Id, DateTime OccurredOn, string EventName, string EventType, string Payload, DateTime? ProcessedOn, string? Error = null);


public class OutboxEventsMiddleware(DbContext dbContext, DomainEventRecorder eventsRecorded) : ICommandBusMiddleware
{
    public async Task Execute(Command command, Func<Task> nextMiddleware)
    {
        await nextMiddleware();

        List<DomainEvent> events = eventsRecorded.RecordedEvents();

        Console.Write("events {0}", events);

        if (events.Count > 0)
        {
            foreach (DomainEvent @event in events)
            {
                var outBoxMessage = new OutboxMessageDto(
                    Id: Guid.NewGuid(),
                    OccurredOn: @event.OccurredAt,
                    EventName: @event.EventName,
EventType: @event.GetType().AssemblyQualifiedName ?? @event.EventName,
                    Payload: JsonSerializer.Serialize(@event, @event.GetType()),
                    ProcessedOn: null);

                _ = dbContext.Set<OutboxMessageDto>().Add(outBoxMessage);
            }
        }
    }
}
