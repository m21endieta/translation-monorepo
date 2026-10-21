
using BackendMonorepo.Cqrs.Core.Infrastructure.Projection;
using BackendMonorepo.Translations.src.Projection.Language.Model;
using BackendMonorepo.Translations.src.Projection.Language.Query;
using Microsoft.AspNetCore.Mvc;

namespace BackendMonorepo.Translations.src.Infrastructure.Projection.Language.Api;

[ApiController]
[Route("languages")]
public class LanguagesController(IQueryBus queryBus) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<LanguageProjection>>> ListLanguages()
    {
        List<LanguageProjection> languages = await queryBus.Ask<List<LanguageProjection>>(new ListLanguagesQuery());

        return Ok(languages);
    }
}
