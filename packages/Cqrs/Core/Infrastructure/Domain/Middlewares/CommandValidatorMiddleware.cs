using BackendMonorepo.Cqrs.Core.Domain;

namespace BackendMonorepo.Cqrs.Core.Infrastructure.Domain.Middlewares;

public class CommandValidatorMiddleware(Func<Type, object> serviceResolver) : ICommandBusMiddleware
{
    public async Task Execute(Command command, Func<Task> nextMiddleware)
    {
        Type commandType = command.GetType();

        Type validatorType = typeof(ICommandValidator<>).MakeGenericType(commandType);

        var validator = serviceResolver(validatorType);

        if (validator != null)
        {
            dynamic dynamicValidator = validator;
            await dynamicValidator.ValidateAsync(command);
        }

        await nextMiddleware();
    }
}
