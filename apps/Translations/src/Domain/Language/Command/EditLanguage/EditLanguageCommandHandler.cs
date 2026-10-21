using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Translations.src.Domain.Language.Model;

namespace BackendMonorepo.Translations.src.Domain.Language.Command.EditLanguage;

public class EditLanguageCommandHandler(ILanguageRepository repository) : ICommandHandler<EditLanguageCommand>
{
    private readonly ILanguageRepository _repository = repository;

    public async Task Execute(EditLanguageCommand command)
    {
        Model.Language language = await _repository.GetLanguageById(command.AggregateId) ?? throw new KeyNotFoundException($"There is no languages with the id {command.AggregateId}");
        language.Edit(command.Flag);

        await _repository.EditLanguage(language);
    }
}
