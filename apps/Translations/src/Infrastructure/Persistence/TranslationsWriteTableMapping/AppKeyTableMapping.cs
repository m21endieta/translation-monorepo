using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendMonorepo.Translations.src.Infrastructure.Persistence.TranslationsWriteTableMapping;

public class AppKeyTableMapping : IEntityTypeConfiguration<AppKeyDto>
{
    public void Configure(EntityTypeBuilder<AppKeyDto> builder)
    {

        _ = builder.ToTable("app_keys");
        _ = builder.HasKey(static x => x.Id);
        _ = builder.Property(static x => x.AppId);
        _ = builder.Property(static x => x.KeyId);

    }
}
