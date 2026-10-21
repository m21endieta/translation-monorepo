using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;

namespace BackendMonorepo.Cqrs.Core.Domain;

public abstract class Command
{
    public AggregateRoot? Aggregate { get; set; }
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime DispatchedAt { get; } = DateTime.UtcNow;


    public abstract string CommandName { get; }
}
