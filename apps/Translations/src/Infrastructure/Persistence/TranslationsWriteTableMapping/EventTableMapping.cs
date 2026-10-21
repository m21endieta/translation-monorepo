using BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Middlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendMonorepo.Translations.src.Infrastructure.Persistence.TranslationsWriteTableMapping;

public class EventTableMapping : IEntityTypeConfiguration<OutboxMessageDto>
{
    public void Configure(EntityTypeBuilder<OutboxMessageDto> builder)
    {

        _ = builder.ToTable("events");
        _ = builder.HasKey(static x => x.Id);
        _ = builder.Property(static x => x.EventName);
        _ = builder.Property(static x => x.EventType);
        _ = builder.Property(static x => x.ProcessedOn);
        _ = builder.Property(static x => x.Payload).HasColumnType("jsonb");
        _ = builder.Property(static x => x.OccurredOn);
        _ = builder.Property(static x => x.Error);

    }
}
