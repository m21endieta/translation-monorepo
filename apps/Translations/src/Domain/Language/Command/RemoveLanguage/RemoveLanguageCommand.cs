using CqrsCommand = BackendMonorepo.Cqrs.Core.Domain.Command;
namespace BackendMonorepo.Translations.src.Domain.Language.Command.RemoveLanguage;

public class RemoveLanguageCommand : CqrsCommand
{
    public required Guid AggregateId { get; init; }
    public override string CommandName => "remove_language";
}
