namespace BackendMonorepo.Cqrs.Core.Projection;

public abstract class Query
{
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime RequestedAt { get; } = DateTime.UtcNow;

    public abstract string QueryName { get; }
}
