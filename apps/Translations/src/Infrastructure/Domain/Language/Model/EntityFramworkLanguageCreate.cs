using BackendMonorepo.Cqrs.EventSourcing.Domain;
using BackendMonorepo.Translations.src.Infrastructure.Persistence;
using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using DomainLanguage = BackendMonorepo.Translations.src.Domain.Language.Model.Language;

namespace BackendMonorepo.Translations.src.Infrastructure.Domain.Language.Model;


public class EntityFrameworkLanguageCreate(TranslationsWriteDbContext writeDbContext, IEventBus eventBus)
{
    public async Task Create(DomainLanguage language)
    {
        LanguageDto languageDto = ToRequest(language);

        _ = writeDbContext.Languages.Add(languageDto);

        await eventBus.Publish([.. language.PullDomainEvents()]);
    }

    private static LanguageDto ToRequest(DomainLanguage language) => new(language.AggregateId, language.Code, language.Flag);
}
