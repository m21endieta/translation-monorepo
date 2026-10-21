
using BackendMonorepo.Cqrs.Core.Domain;
using BackendMonorepo.Translations.src.Domain.Language.Command.CreateLanguage;
using BackendMonorepo.Translations.src.Domain.Language.Command.EditLanguage;
using BackendMonorepo.Translations.src.Domain.Language.Command.RemoveLanguage;
using Microsoft.AspNetCore.Mvc;

namespace BackendMonorepo.Translations.src.Infrastructure.Domain.Language.Api;

public record CreateLanguageRequest(Guid Id, string Code, string Flag);
public record EditLanguageRequest(Guid Id, string Flag);

public record RemoveLanguageRequest(Guid Id);

[ApiController]
[Route("language")]
public class LanguageController(ICommandBus commandBus) : ControllerBase
{
    [HttpPost("create-language")]
    public async Task<IActionResult> CreateLanguage([FromBody] CreateLanguageRequest request)
    {

        var command = new CreateLanguageCommand { AggregateId = request.Id, Code = request.Code, Flag = request.Flag };

        await commandBus.Dispatch(command);

        return Accepted();
    }

    [HttpPost("edit-language")]
    public async Task<IActionResult> EditLanguage([FromBody] EditLanguageRequest request)
    {

        var command = new EditLanguageCommand { AggregateId = request.Id, Flag = request.Flag };

        await commandBus.Dispatch(command);

        return Accepted();
    }

    [HttpPost("remove-language")]
    public async Task<IActionResult> Remove([FromBody] RemoveLanguageRequest request)
    {

        var command = new RemoveLanguageCommand { AggregateId = request.Id };

        await commandBus.Dispatch(command);

        return Accepted();
    }
}
