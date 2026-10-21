using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendMonorepo.Translations.src.Infrastructure.Persistence.TranslationsWriteTableMapping;

public class LanguageTableMapping : IEntityTypeConfiguration<LanguageDto>
{
    public void Configure(EntityTypeBuilder<LanguageDto> builder)
    {

        _ = builder.ToTable("languages");
        _ = builder.HasKey(static x => x.Id);
        _ = builder.Property(static x => x.Code);
        _ = builder.Property(static x => x.Flag);

    }
}
