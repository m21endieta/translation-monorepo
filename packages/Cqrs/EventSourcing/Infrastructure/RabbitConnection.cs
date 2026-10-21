using RabbitMQ.Client;

namespace BackendMonorepo.Cqrs.EventSourcing.Infrastructure;

public sealed class RabbitConnectionProvider(ConnectionFactory factory) : IAsyncDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IConnection? _connection;

    public async Task<IConnection> GetConnectionAsync(CancellationToken ct)
    {
        if (_connection is { IsOpen: true })
        {
            return _connection;
        }

        await _gate.WaitAsync(ct);
        try
        {
            if (_connection is { IsOpen: true })
            {
                return _connection;
            }

            _connection = await ConnectWithRetryAsync(ct);
            return _connection;
        }
        finally
        {
            _ = _gate.Release();
        }
    }

    private async Task<IConnection> ConnectWithRetryAsync(CancellationToken ct)
    {
        var attempt = 0;
        while (true)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                return await factory.CreateConnectionAsync(ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                attempt++;
                var delay = TimeSpan.FromSeconds(Math.Min(30, attempt * 2));
                Console.WriteLine($"[Rabbit] Conexión fallida (intento {attempt}): {ex.Message}. Reintento en {delay.TotalSeconds:n0}s.");
                await Task.Delay(delay, ct);
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        _gate.Dispose();
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }
    }
}
