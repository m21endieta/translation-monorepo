using BackendMonorepo.Cqrs.EventSourcing.Domain;
using BackendMonorepo.Translations.src.Infrastructure.Persistence;
using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using DomainLanguage = BackendMonorepo.Translations.src.Domain.Language.Model.Language;

namespace BackendMonorepo.Translations.src.Infrastructure.Domain.Language.Model;


public class EntityFrameworkLanguageEdit(TranslationsWriteDbContext writeDbContext, IEventBus eventBus)
{
    public async Task Edit(DomainLanguage language)
    {
        _ = writeDbContext.Languages.Update(ToRequest(language));

        await eventBus.Publish([.. language.PullDomainEvents()]);
    }

    private static LanguageDto ToRequest(DomainLanguage language) => new(language.AggregateId, language.Code, language.Flag);
}
