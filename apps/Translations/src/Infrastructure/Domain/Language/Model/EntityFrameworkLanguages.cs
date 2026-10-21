using BackendMonorepo.Cqrs.EventSourcing.Domain;
using BackendMonorepo.Translations.src.Domain.Language.Model;
using BackendMonorepo.Translations.src.Infrastructure.Persistence;
using DomainLanguage = BackendMonorepo.Translations.src.Domain.Language.Model.Language;

namespace BackendMonorepo.Translations.src.Infrastructure.Domain.Language.Model;


public class EntityFrameworkLanguages(TranslationsWriteDbContext dbContext, IEventBus eventBus) : ILanguageRepository
{
    private readonly EntityFrameworkLanguageCreate _entityFrameworkLanguageCreate = new(dbContext, eventBus);
    private readonly EntityFrameworkLanguageEdit _entityFrameworkLanguageEdit = new(dbContext, eventBus);
    private readonly EntityFrameworkLanguageGetById _entityFrameworkLanguageGetById = new(dbContext);
    private readonly EntityFrameworkLanguageRemove _entityFrameworkLanguageRemove = new(dbContext, eventBus);

    public async Task CreateLanguage(DomainLanguage language) => await _entityFrameworkLanguageCreate.Create(language);
    public async Task<DomainLanguage> GetLanguageById(Guid id) => await _entityFrameworkLanguageGetById.Get(id);
    public async Task EditLanguage(DomainLanguage language) => await _entityFrameworkLanguageEdit.Edit(language);

    public async Task RemoveLanguage(DomainLanguage language) => await _entityFrameworkLanguageRemove.Remove(language);


}
