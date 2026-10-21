using CqrsCommand = BackendMonorepo.Cqrs.Core.Domain.Command;
namespace BackendMonorepo.Translations.src.Domain.Language.Command.CreateLanguage;

public class CreateLanguageCommand : CqrsCommand
{
    public required Guid AggregateId { get; init; }
    public required string Code { get; init; }
    public required string Flag { get; init; }
    public override string CommandName => "create_language";
}
