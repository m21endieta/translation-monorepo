namespace BackendMonorepo.Translations.src.Domain.Language.Model;

public interface ILanguageRepository : ILanguageRehydrateRepository
{

    Task CreateLanguage(Language language);
    Task EditLanguage(Language language);

    Task RemoveLanguage(Language language);
}

public interface ILanguageRehydrateRepository
{
    Task<Language> GetLanguageById(Guid id);
}
