
using IQuery = BackendMonorepo.Cqrs.Core.Projection.Query;

namespace BackendMonorepo.Translations.src.Projection.Language.Query;

public class ListLanguagesQuery : IQuery
{
    public override string QueryName => "list_languages";
}
