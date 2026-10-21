namespace BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;

public class TranslationReadDto
{
    public Guid AppId { get; set; }
    public string AppCode { get; set; } = default!;
    public string AppName { get; set; } = default!;
    public string? AppIcon { get; set; }
    public Guid LanguageId { get; set; }
    public string LanguageCode { get; set; } = default!;
    public string? LanguageFlag { get; set; }
    public string Translations { get; set; } = "{}";

}
