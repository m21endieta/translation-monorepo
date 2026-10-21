using BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Middlewares;
using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using Microsoft.EntityFrameworkCore;

namespace BackendMonorepo.Translations.src.Infrastructure.Persistence;

public class TranslationsWriteDbContext(DbContextOptions<TranslationsWriteDbContext> options) : DbContext(options)
{
    public DbSet<LanguageDto> Languages => Set<LanguageDto>();
    public DbSet<AppDto> Apps => Set<AppDto>();
    public DbSet<TranslationKeyDto> TranslationKeys => Set<TranslationKeyDto>();
    public DbSet<AppKeyDto> AppKeys => Set<AppKeyDto>();
    public DbSet<TranslationDto> Translations => Set<TranslationDto>();
    public DbSet<OutboxMessageDto> Events => Set<OutboxMessageDto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        _ = modelBuilder.ApplyConfigurationsFromAssembly(typeof(TranslationsWriteDbContext).Assembly);
    }
}
