using BackendMonorepo.Translations.src.Infrastructure.Persistence;
using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using Microsoft.EntityFrameworkCore;
using DomainLanguage = BackendMonorepo.Translations.src.Domain.Language.Model.Language;

namespace BackendMonorepo.Translations.src.Infrastructure.Domain.Language.Model;

public class EntityFrameworkLanguageGetById(TranslationsWriteDbContext writeDbContext)
{
    public async Task<DomainLanguage> Get(Guid id)
    {
        LanguageDto? languageDto = await writeDbContext.Languages.AsNoTracking().FirstOrDefaultAsync(entity => entity.Id == id) ?? throw new KeyNotFoundException($"No language in the datasource table");
        return ToDomain(languageDto);
    }

    private static DomainLanguage ToDomain(LanguageDto languageDto) => new(languageDto.Id, languageDto.Code, languageDto.Flag);
}

