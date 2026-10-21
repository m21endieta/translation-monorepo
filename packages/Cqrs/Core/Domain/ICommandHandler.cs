namespace BackendMonorepo.Cqrs.Core.Domain;

public interface ICommandHandler<TCommand>
    where TCommand : Command
{
    Task Execute(TCommand command);
}
