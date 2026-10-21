using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Cqrs.Core.Infrastructure.Domain.Middlewares;
using Microsoft.EntityFrameworkCore;

namespace BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Middlewares;

public class UnitOfWorkMiddleware(DbContext dbContext) : ICommandBusMiddleware
{
    public async Task Execute(Command command, Func<Task> nextMiddleware)
    {
        await nextMiddleware();

        _ = await dbContext.SaveChangesAsync();
    }
}
