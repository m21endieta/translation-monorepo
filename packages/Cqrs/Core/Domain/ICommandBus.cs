namespace BackendMonorepo.Cqrs.Core.Domain;

public interface ICommandBus
{
    Task Dispatch(Command command);
}
