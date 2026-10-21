using BackendMonorepo.Cqrs.EventSourcing.Infrastructure.ProcessManager;
using BackendMonorepo.Translations.src.Domain.Language.Model.Events;

namespace BackendMonorepo.Translations.src.Infrastructure.ProcessManagers;


public class ConsoleWhenLanguageCreated() : IProcessManager<LanguageCreated>
{
    public Task Process(LanguageCreated domainEvent)
    {
        Console.WriteLine(domainEvent + "Evento creado");
        return Task.CompletedTask;
    }
}
