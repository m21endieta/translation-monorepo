using System.Text.Json;
using System.Text.RegularExpressions;
using BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Projections;
using BackendMonorepo.Translations.src.Domain.Language.Model.Events;
using BackendMonorepo.Translations.src.Infrastructure.Persistence;
using BackendMonorepo.Translations.src.Infrastructure.Persistence.DTO;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

namespace BackendMonorepo.Translations.src.Infrastructure.Projection.Language.Consumer;

public class LanguageConsumer(IServiceScopeFactory s, IConnection c) : RabbitConsumer(s, c)
{
    protected override string QueueName => "projection.languages";

    protected override Type[] SubscribedTo => [typeof(LanguageCreated)];

    protected override async Task Handle(string eventName, string payload, IServiceProvider sp, CancellationToken ct)
    {
        TranslationsReadDbContext readDb = sp.GetRequiredService<TranslationsReadDbContext>();

        await Task.WhenAll(OnLanguageCreated(eventName, payload, readDb, ct));
    }
    private static async Task OnLanguageCreated(string eventName, string payload, TranslationsReadDbContext readDb, CancellationToken ct)
    {
        if (eventName == EventNameOf(typeof(LanguageCreated)))
        {
            LanguageCreated e = JsonSerializer.Deserialize<LanguageCreated>(payload)!;

            var existing = await readDb.Translations.AsNoTracking().AnyAsync(x => x.LanguageId == e.AggregateId, ct);

            if (!existing)
            {
                _ = readDb.Translations.Add(new TranslationReadDto { LanguageId = e.AggregateId, LanguageCode = e.Code, LanguageFlag = e.Flag });
            }

            _ = await readDb.SaveChangesAsync(ct);
        }
    }

    private static string EventNameOf(Type t) =>
    Regex.Replace(t.Name, "(?<=.)([A-Z])", "_$1").ToLowerInvariant();
}
