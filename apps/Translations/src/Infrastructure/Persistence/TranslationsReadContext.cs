using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using Microsoft.EntityFrameworkCore;

namespace BackendMonorepo.Translations.src.Infrastructure.Persistence;

public class TranslationsReadDbContext(DbContextOptions<TranslationsReadDbContext> options) : DbContext(options)
{
    public DbSet<TranslationReadDto> Translations => Set<TranslationReadDto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.Entity<TranslationReadDto>(static e =>
        {
            _ = e.ToTable("translations");
            _ = e.HasKey(static x => new { x.AppCode, x.LanguageCode });
            _ = e.Property(static x => x.AppId);
            _ = e.Property(static x => x.AppName);
            _ = e.Property(static x => x.AppIcon);
            _ = e.Property(static x => x.LanguageId);
            _ = e.Property(static x => x.LanguageFlag);
            _ = e.Property(static x => x.Translations).HasColumnType("jsonb");
        });
    }
}
