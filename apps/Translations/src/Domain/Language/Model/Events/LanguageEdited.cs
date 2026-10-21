using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;

namespace BackendMonorepo.Translations.src.Domain.Language.Model.Events;

public class LanguageEdited : DomainEvent
{
    public required Guid AggregateId { get; init; }

    public required string Flag { get; init; }

    public override string EventName => "language_edited";
}
