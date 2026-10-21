using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendMonorepo.Translations.src.Infrastructure.Persistence.TranslationsWriteTableMapping;

public class AppTableMapping : IEntityTypeConfiguration<AppDto>
{
    public void Configure(EntityTypeBuilder<AppDto> builder)
    {

        _ = builder.ToTable("apps");
        _ = builder.HasKey(static x => x.Id);
        _ = builder.Property(static x => x.Code);
        _ = builder.Property(static x => x.Name);
        _ = builder.Property(static x => x.Icon);

    }
}
