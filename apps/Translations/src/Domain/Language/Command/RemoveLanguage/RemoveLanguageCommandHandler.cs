using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Translations.src.Domain.Language.Model;

namespace BackendMonorepo.Translations.src.Domain.Language.Command.RemoveLanguage;

public class RemoveLanguageLanguageCommandHandler(ILanguageRepository repository) : ICommandHandler<RemoveLanguageCommand>
{
    private readonly ILanguageRepository _repository = repository;

    public async Task Execute(RemoveLanguageCommand command)
    {
        Model.Language language = await _repository.GetLanguageById(command.AggregateId) ?? throw new KeyNotFoundException($"There is no languages with the id {command.AggregateId}");

        language.Remove();

        await _repository.RemoveLanguage(language);
    }
}
