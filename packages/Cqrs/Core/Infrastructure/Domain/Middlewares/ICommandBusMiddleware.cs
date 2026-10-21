using BackendMonorepo.Cqrs.Core.Domain;

namespace BackendMonorepo.Cqrs.Core.Infrastructure.Domain.Middlewares;

public interface ICommandBusMiddleware
{
    Task Execute(Command command, Func<Task> nextMiddleware);
}
