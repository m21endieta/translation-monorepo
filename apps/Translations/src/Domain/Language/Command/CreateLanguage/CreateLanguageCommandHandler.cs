using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Translations.src.Domain.Language.Model;

namespace BackendMonorepo.Translations.src.Domain.Language.Command.CreateLanguage;

public class CreateLanguageCommandHandler(ILanguageRepository repository) : ICommandHandler<CreateLanguageCommand>
{
    private readonly ILanguageRepository _repository = repository;

    public async Task Execute(CreateLanguageCommand command)
    {
        var language = Model.Language.Create(command.AggregateId, command.Code, command.Flag);

        await _repository.CreateLanguage(language);
    }
}
