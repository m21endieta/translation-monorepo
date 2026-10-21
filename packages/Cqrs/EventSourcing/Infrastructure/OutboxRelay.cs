using System.Text;
using BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Middlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;

namespace BackendMonorepo.Cqrs.EventSourcing.Infrastructure;

/// <summary>
/// Segunda mitad del patrón outbox: lee de la tabla de eventos las filas que aún
/// no se han publicado (ProcessedOn == null), las manda al exchange de RabbitMQ y
/// las marca como procesadas. Corre como proceso de fondo, desacoplado de la
/// transacción de negocio. Garantía: at-least-once (los consumidores deben ser idempotentes).
///
/// IMPORTANTE: esta versión asume UN ÚNICO relay activo. La consulta del lote es LINQ
/// puro y NO reclama filas con bloqueo, así que dos relays a la vez publicarían duplicados.
/// Para varias instancias: o se deja solo una activa (despliegue con 1 réplica / advisory
/// lock), o se pasa al patrón de "claim" optimista (ver notas).
/// </summary>
/// <typeparam name="TDbContext">El DbContext que contiene la tabla de outbox.</typeparam>
public class OutboxRelay(IServiceScopeFactory scopes, IConnection connection, Func<IServiceProvider, DbContext> outboxDbContext) : BackgroundService
{
    // Mismo exchange al que se suscribe RabbitConsumer. (Ideal: extraerlo a una constante compartida.)
    private const string _exchangeName = "domain-events";
    private const int _batchSize = 100;
    private static readonly TimeSpan _idleDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan _errorBackoff = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Canal con publisher confirms: cada BasicPublishAsync espera el ACK del broker.
        // Si el broker no confirma, lanza excepción -> NO marcamos el evento como procesado.
        var channelOptions = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);

        await using IChannel channel = await connection.CreateChannelAsync(channelOptions, stoppingToken);

        // Declaración idempotente: si el consumidor aún no arrancó, el exchange existe igual.
        await channel.ExchangeDeclareAsync(_exchangeName, ExchangeType.Topic, durable: true, cancellationToken: stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var published = await PublishPendingBatchAsync(channel, stoppingToken);

                // Si vaciamos un lote completo, probablemente hay más: reintentamos ya.
                // Si no, esperamos antes del siguiente sondeo.
                if (published < _batchSize)
                {
                    await Task.Delay(_idleDelay, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // Fallo de BD o de broker: esperamos y reintentamos. Los eventos siguen
                // en la tabla sin ProcessedOn, así que no se pierde ninguno.
                Console.WriteLine($"[OutboxRelay] Error en el ciclo: {ex.Message}");
                await Task.Delay(_errorBackoff, stoppingToken);
            }
        }
    }

    private async Task<int> PublishPendingBatchAsync(IChannel channel, CancellationToken ct)
    {
        // Scope propio por iteración: el DbContext es Scoped y este servicio es Singleton,
        // así que no se puede inyectar directamente; hay que abrir un scope cada vez.
        using IServiceScope scope = scopes.CreateScope();
        DbContext db = outboxDbContext(scope.ServiceProvider);

        // Consulta 100% LINQ, sin SQL crudo. Segura mientras solo haya UN relay activo.
        List<OutboxMessageDto> pending = await db.Set<OutboxMessageDto>()
            .Where(e => e.ProcessedOn == null)
            .OrderBy(e => e.OccurredOn)   // orden global de ocurrencia (un solo relay => orden estricto)
            .Take(_batchSize)
            .ToListAsync(ct);

        if (pending.Count == 0)
        {
            return 0;
        }

        var publishedIds = new List<Guid>(pending.Count);

        try
        {
            foreach (OutboxMessageDto message in pending)
            {
                var properties = new BasicProperties
                {
                    Persistent = true,                 // sobrevive a reinicios del broker (exchange/cola durables)
                    MessageId = message.Id.ToString(), // permite deduplicar en el consumidor
                    Type = message.EventName,
                    ContentType = "application/json",
                };

                var body = Encoding.UTF8.GetBytes(message.Payload);

                // routing key = EventName, la clave con la que RabbitConsumer hace el binding.
                await channel.BasicPublishAsync(
                    exchange: _exchangeName,
                    routingKey: message.EventName,
                    mandatory: false,
                    basicProperties: properties,
                    body: body,
                    cancellationToken: ct);

                publishedIds.Add(message.Id);
            }
        }
        finally
        {
            // Marcamos como procesados SOLO los confirmados; el resto se reintenta en el
            // próximo ciclo, manteniendo el orden. ExecuteUpdate evita mutar el record inmutable.
            if (publishedIds.Count > 0)
            {
                DateTime processedOn = DateTime.UtcNow;
                _ = await db.Set<OutboxMessageDto>()
                    .Where(e => publishedIds.Contains(e.Id))
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.ProcessedOn, processedOn), ct);
            }
        }

        return publishedIds.Count;
    }
}
