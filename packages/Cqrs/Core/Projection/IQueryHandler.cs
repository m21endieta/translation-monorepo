namespace BackendMonorepo.Cqrs.Core.Projection;

public interface IQueryHandler<TQuery, TResult>
    where TQuery : Query
{
    Task<TResult> Execute(TQuery query);
}
