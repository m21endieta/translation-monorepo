namespace BackendMonorepo.Cqrs.Core.Domain;

public interface ICommandValidator<in TCommand> where TCommand : Command
{
    Task ValidateAsync(TCommand command);
}
