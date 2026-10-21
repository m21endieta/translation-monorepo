using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Cqrs.Core.Infrastructure.Domain.Middlewares;

namespace BackendMonorepo.Cqrs.Core.Infrastructure.Domain;

public class SyncCommandBus(IEnumerable<ICommandBusMiddleware> middlewares) : ICommandBus
{
    private readonly Func<Command, Task> _pipeline = middlewares.Reverse().Aggregate<ICommandBusMiddleware, Func<Command, Task>>(
        _ => Task.CompletedTask,
        (next, middleware) => command => middleware.Execute(command, () => next(command)));

    public Task Dispatch(Command command) => _pipeline(command);

    public static ICommandBus Link(IEnumerable<ICommandBusMiddleware> middlewares) => new SyncCommandBus(middlewares);

}
