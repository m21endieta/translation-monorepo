using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;

namespace BackendMonorepo.Translations.src.Domain.Language.Model.Events;

public class LanguageRemoved : DomainEvent
{
    public required Guid AggregateId { get; init; }

    public override string EventName => "language_removed";
}
