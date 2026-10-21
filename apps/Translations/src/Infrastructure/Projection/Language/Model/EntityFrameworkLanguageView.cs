using BackendMonorepo.Translations.src.Infrastructure.Persistence;
using BackendMonorepo.Translations.src.Projection.Language.Model;
using Microsoft.EntityFrameworkCore;

namespace BackendMonorepo.Translations.src.Infrastructure.Projection.Language.Model;


public class EntityFrameworkLanguageView(TranslationsReadDbContext db) : ILanguageView
{
    private readonly TranslationsReadDbContext _readDbContext = db;
    public async Task<List<LanguageProjection>> ListLanguages() => await _readDbContext.Translations.Select(static language => new LanguageProjection(language.LanguageCode, language.LanguageFlag)).ToListAsync();
}
