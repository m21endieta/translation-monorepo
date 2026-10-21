using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendMonorepo.Translations.src.Infrastructure.Persistence.TranslationsWriteTableMapping;

public class TranslationTableMapping : IEntityTypeConfiguration<TranslationDto>
{
    public void Configure(EntityTypeBuilder<TranslationDto> builder)
    {

        _ = builder.ToTable("translations");
        _ = builder.HasKey(static x => x.KeyId);
        _ = builder.Property(static x => x.EsEs).HasColumnName("es_ES");
        _ = builder.Property(static x => x.EnUs).HasColumnName("en_US");

    }
}
