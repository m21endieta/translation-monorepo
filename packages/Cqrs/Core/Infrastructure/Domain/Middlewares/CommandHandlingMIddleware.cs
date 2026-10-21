using BackendMonorepo.Cqrs.Core.Domain;

namespace BackendMonorepo.Cqrs.Core.Infrastructure.Domain.Middlewares;

public class CommandHandlingMiddleware(Dictionary<Type, Type> commandHandlers, Func<Type, object> commandResolver) : ICommandBusMiddleware
{
    public async Task Execute(Command command, Func<Task> nextMiddleware)
    {
        Type commandType = command.GetType();

        if (!commandHandlers.TryGetValue(commandType, out Type? commandHandler))
        {
            throw new InvalidOperationException(
                $"There is no command handler registered for '{command.CommandName}'");
        }

        dynamic handler = commandResolver(commandHandler);

        await handler.Execute((dynamic)command);
    }
}
