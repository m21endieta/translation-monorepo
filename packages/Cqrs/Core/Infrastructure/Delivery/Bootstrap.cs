using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Cqrs.Core.Infrastructure.Logger;
using BackendMonorepo.Cqrs.Core.Projection;
using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;
using BackendMonorepo.Cqrs.EventSourcing.Infrastructure;
using BackendMonorepo.Cqrs.EventSourcing.Infrastructure.ProcessManager;
using BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace BackendMonorepo.Cqrs.Core.Infrastructure.Delivery;

public record BootstrapArgs(IServiceCollection Services, Func<IServiceProvider, DbContext> EventDbContext, ILogger Logger);

public class Bootstrap(BootstrapArgs args)
{
    private readonly IServiceCollection _services = args.Services;
    private readonly Func<IServiceProvider, DbContext> _eventDbContext = args.EventDbContext;
    private readonly ILogger _logger = args.Logger;
    private readonly Dictionary<Type, Type> _queryHandlers = [];
    private readonly Dictionary<Type, Type> _commandHandlers = [];
    private readonly Dictionary<Type, List<Type>> _processManagers = [];

    public Bootstrap Query<TQuery, TResult, THandler>(Action<IServiceCollection>? deps = null)
        where TQuery : Query
        where THandler : class, IQueryHandler<TQuery, TResult>
    {
        _ = _services.AddScoped<THandler>();
        deps?.Invoke(_services);

        _queryHandlers[typeof(TQuery)] = typeof(THandler);

        return this;
    }

    public Bootstrap Command<TCommand, THandler>(Action<IServiceCollection>? deps = null)
        where TCommand : Command
        where THandler : class, ICommandHandler<TCommand>
    {
        _ = _services.AddScoped<THandler>();
        deps?.Invoke(_services);

        _commandHandlers[typeof(TCommand)] = typeof(THandler);

        return this;
    }

    public Bootstrap ProcessManager<TDomainEvent, TProcessManager>(Action<IServiceCollection>? deps = null)
        where TDomainEvent : DomainEvent
        where TProcessManager : class, IProcessManager<TDomainEvent>
    {
        _ = _services.AddScoped<TProcessManager>();
        deps?.Invoke(_services);

        Type eventType = typeof(TDomainEvent);

        if (!_processManagers.TryGetValue(eventType, out List<Type>? list))
        {
            list = [];
            _processManagers[eventType] = list;
        }

        list.Add(typeof(TProcessManager));

        return this;
    }

    public Bootstrap Consumer<TConsumer>(Action<IServiceCollection>? deps = null)
    where TConsumer : RabbitConsumer
    {
        _ = _services.AddHostedService<TConsumer>();
        deps?.Invoke(_services);
        return this;
    }

    public Bootstrap WithOutboxRelay()
    {
        _ = _services.AddHostedService(sp => new OutboxRelay(
            sp.GetRequiredService<IServiceScopeFactory>(),
            sp.GetRequiredService<IConnection>(),
            _eventDbContext));
        return this;
    }

    public void Build()
    {
        _ = _services.AddSingleton(_queryHandlers);
        _ = _services.AddSingleton(_commandHandlers);
        _ = _services.AddSingleton(_processManagers);

        _ = _services.AddScoped(sp => BaseBootstrap.Buses(new BaseBootstrapArg(Queries: _queryHandlers, Commands: _commandHandlers, ProcessManagers: _processManagers, Provider: sp, Context: _eventDbContext(sp), Logger: _logger)));

        _ = _services.AddScoped(sp => sp.GetRequiredService<BaseBootstrapReturn>().QueryBus);
        _ = _services.AddScoped(sp => sp.GetRequiredService<BaseBootstrapReturn>().CommandBus);
        _ = _services.AddScoped<DomainEventRecorder>();
        _ = _services.AddScoped(sp => sp.GetRequiredService<BaseBootstrapReturn>().EventBus);

    }
}
