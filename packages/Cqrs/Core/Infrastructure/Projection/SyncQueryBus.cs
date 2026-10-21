using BackendMonorepo.Cqrs.Core.Projection;
using Microsoft.Extensions.DependencyInjection;

namespace BackendMonorepo.Cqrs.Core.Infrastructure.Projection;


public interface IQueryBus
{
    Task<TResult> Ask<TResult>(Query query);
}

public class SyncQueryBus(Dictionary<Type, Type> queryHandlers,
    IServiceProvider provider) : IQueryBus
{
    public async Task<TResult> Ask<TResult>(Query query)
    {
        Type type = query.GetType();

        if (!queryHandlers.TryGetValue(type, out Type? registeredHandler))
        {
            throw new InvalidOperationException(
                $"There is no command handler registered for '{query.QueryName}'");
        }

        dynamic handler = provider.GetRequiredService(registeredHandler);
        return await handler.Execute((dynamic)query);
    }
}
