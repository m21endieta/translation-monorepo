namespace BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;

public class LanguageDto(Guid id, string code, string flag)
{

    public Guid Id { get; init; } = id;
    public string Code { get; init; } = code;
    public string Flag { get; init; } = flag;
}

public class AppDto(Guid id, string code, string name, string? icon)
{

    public Guid Id { get; init; } = id;
    public string Code { get; init; } = code;
    public string Name { get; init; } = name;
    public string? Icon { get; init; } = icon;
}

public class TranslationKeyDto(Guid id, string key)
{

    public Guid Id { get; init; } = id;
    public string Key { get; init; } = key;
}

public class AppKeyDto(Guid id, Guid appId, Guid keyId)
{

    public Guid Id { get; init; } = id;
    public Guid AppId { get; init; } = appId;
    public Guid KeyId { get; init; } = keyId;
}

public class TranslationDto(Guid keyId, string? esEs, string? enUs)
{

    public Guid KeyId { get; init; } = keyId;
    public string? EsEs { get; init; } = esEs;
    public string? EnUs { get; init; } = enUs;
}
