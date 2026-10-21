using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;
using BackendMonorepo.Translations.src.Domain.Language.Model.Events;

namespace BackendMonorepo.Translations.src.Domain.Language.Model;


public class Language(Guid languageId, string code, string flag) : AggregateRoot(languageId)
{
    public string Code { get; private set; } = code;
    public string Flag { get; private set; } = flag;


    public static Language Create(Guid languageId, string code, string flag)
    {
        var language = new Language(languageId, code, flag);

        language.Record(new LanguageCreated { AggregateId = languageId, Code = code, Flag = flag });

        return language;
    }

    public void Edit(string? newFlag)
    {
        ArgumentException.ThrowIfNullOrEmpty(newFlag);

        Flag = newFlag;
        Record(new LanguageEdited { AggregateId = AggregateId, Flag = Flag });
    }

    public void Remove() => Record(new LanguageRemoved { AggregateId = AggregateId });
}
