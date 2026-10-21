using CqrsCommand = BackendMonorepo.Cqrs.Core.Domain.Command;
namespace BackendMonorepo.Translations.src.Domain.Language.Command.EditLanguage;

public class EditLanguageCommand : CqrsCommand
{
    public required Guid AggregateId { get; init; }
    public required string Flag { get; init; }
    public override string CommandName => "edit_language";
}
