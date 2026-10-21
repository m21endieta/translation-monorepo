using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Cqrs.Core.Infrastructure.Logger;

namespace BackendMonorepo.Cqrs.Core.Infrastructure.Domain.Middlewares;


public class LoggingMiddleware(ILogger logger) : ICommandBusMiddleware
{
    public async Task Execute(Command command, Func<Task> nextMiddleware)
    {
        logger.InformationLog("[CommandBus] Executing command: {0} (ID: {1})", command.CommandName, command.CommandId);

        await nextMiddleware();

        logger.InformationLog("End of {0}", command.CommandName);
    }
}
