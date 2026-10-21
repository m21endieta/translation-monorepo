using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendMonorepo.Translations.src.Infrastructure.Persistence.TranslationsWriteTableMapping;

public class TranslationKeyTableMapping : IEntityTypeConfiguration<TranslationKeyDto>
{
    public void Configure(EntityTypeBuilder<TranslationKeyDto> builder)
    {

        _ = builder.ToTable("translation_keys");
        _ = builder.HasKey(static x => x.Id);
        _ = builder.Property(static x => x.Key);

    }
}
