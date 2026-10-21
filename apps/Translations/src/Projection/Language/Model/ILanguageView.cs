namespace BackendMonorepo.Translations.src.Projection.Language.Model;

public interface ILanguageView
{
    Task<List<LanguageProjection>> ListLanguages();
}
