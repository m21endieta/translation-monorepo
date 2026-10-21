using System.Text;
using BackendMonorepo.Cqrs.EventSourcing.Domain.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BackendMonorepo.Cqrs.EventSourcing.Infrastructure.Projections;

public abstract class RabbitConsumer(IServiceScopeFactory scopes, IConnection connection) : BackgroundService
{
    protected abstract string QueueName { get; }
    protected abstract Type[] SubscribedTo { get; }
    protected abstract Task Handle(string eventName, string payload, IServiceProvider sp, CancellationToken ct);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IChannel channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.ExchangeDeclareAsync("domain-events", ExchangeType.Topic, durable: true, cancellationToken: stoppingToken);
        _ = await channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);

        foreach (Type eventType in SubscribedTo)
        {
            var routingKey = RoutingKeyFor(eventType);
            await channel.QueueBindAsync(QueueName, "domain-events", routingKey, cancellationToken: stoppingToken);
        }

        await channel.BasicQosAsync(0, 10, false, cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                using IServiceScope scope = scopes.CreateScope();
                var payload = Encoding.UTF8.GetString(ea.Body.Span);
                await Handle(ea.RoutingKey, payload, scope.ServiceProvider, stoppingToken);
                await channel.BasicAckAsync(ea.DeliveryTag, false, cancellationToken: stoppingToken);
            }
            catch
            {
                await channel.BasicNackAsync(ea.DeliveryTag, false, requeue: false, cancellationToken: stoppingToken);
            }
        };

        _ = await channel.BasicConsumeAsync(QueueName, autoAck: false, consumer, cancellationToken: stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
        await channel.CloseAsync(cancellationToken: stoppingToken);
    }

    private static string RoutingKeyFor(Type eventType)
    {

        var instance = (DomainEvent)Activator.CreateInstance(eventType)!;
        return instance.EventName;
    }
}
