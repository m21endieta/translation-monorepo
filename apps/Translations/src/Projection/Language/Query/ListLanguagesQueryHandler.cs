using BackendMonorepo.Cqrs.Core.Projection;
using BackendMonorepo.Translations.src.Projection.Language.Model;

namespace BackendMonorepo.Translations.src.Projection.Language.Query;

public class ListLanguagesHandler(ILanguageView view) : IQueryHandler<ListLanguagesQuery, List<LanguageProjection>>
{
    private readonly ILanguageView _view = view;
    public Task<List<LanguageProjection>> Execute(ListLanguagesQuery query) => _view.ListLanguages();
}
