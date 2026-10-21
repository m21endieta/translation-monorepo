using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Cqrs.Core.Infrastructure.Domain;
using BackendMonorepo.Cqrs.Core.Infrastructure.Domain.Middlewares;
using BackendMonorepo.Cqrs.Core.Infrastructure.Logger;
using BackendMonorepo.Cqrs.Core.Infrastructure.Projection;
using BackendMonorepo.Cqrs.EventSourcing.Domain;
using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;
using BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Middlewares;
using BackendMonorepo.Cqrs.EventSourcing.Infrastructure.ProcessManager;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BackendMonorepo.Cqrs.Core.Infrastructure.Delivery;

public record BaseBootstrapArg(Dictionary<Type, Type> Queries, Dictionary<Type, Type> Commands, Dictionary<Type, List<Type>> ProcessManagers, IServiceProvider Provider, DbContext Context, ILogger Logger);

public record BaseBootstrapReturn(IQueryBus QueryBus, ICommandBus CommandBus, IEventBus EventBus);

public static class BaseBootstrap
{
    public static BaseBootstrapReturn Buses(BaseBootstrapArg args)
    {

        DomainEventRecorder recorder = args.Provider.GetRequiredService<DomainEventRecorder>();
        IEventBus processManagerBus = new ProcessManagerBus(args.ProcessManagers, args.Provider);

        List<ICommandBusMiddleware> commandBusMiddlewares = [
            new LoggingMiddleware(args.Logger),
            new CommandValidatorMiddleware(type => args.Provider.GetService(type)!),
            new ProcessManagerPublishingMiddleware(processManagerBus, recorder, args.Logger),
            new UnitOfWorkMiddleware(args.Context),
            new OutboxEventsMiddleware(args.Context, recorder),
            new CommandHandlingMiddleware(args.Commands, type => args.Provider.GetService(type)!),
        ];

        ICommandBus commandBus = SyncCommandBus.Link([.. commandBusMiddlewares]);
        IQueryBus queryBus = new SyncQueryBus(args.Queries, args.Provider);
        IEventBus inMemoryEventBus = new InMemoryEventBus(recorder);

        return new BaseBootstrapReturn(QueryBus: queryBus, CommandBus: commandBus, EventBus: inMemoryEventBus);
    }
}
